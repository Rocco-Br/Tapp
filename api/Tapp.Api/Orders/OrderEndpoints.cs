using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tapp.Api.Auth;
using Tapp.Api.Data;

namespace Tapp.Api.Orders;

public record PlaceOrderLine(int ProductId, List<int>? OptionIds, int Quantity);

public record PlaceOrderRequest(List<PlaceOrderLine> Lines, string? GuestId = null, Guid? Key = null);

public record PlacedOrderDto(int Id, int TotalCents);

public record OrderLineDto(string ProductName, string OptionsText, int Quantity, int UnitPriceCents, Guid? PictureId, string? Category);

public record OrderDto(
    int Id, DateTime CreatedAt, OrderStatus Status, string GuestName, string PlacedByName,
    List<OrderLineDto> Lines, int TotalCents);

public record ChangeStatusRequest(OrderStatus? Status);

public static class OrderEndpoints
{
    public const int MaxItems = 10;

    private static readonly HashSet<(OrderStatus From, OrderStatus To)> Transitions =
    [
        (OrderStatus.New, OrderStatus.Preparing),
        (OrderStatus.Preparing, OrderStatus.New),
        (OrderStatus.Preparing, OrderStatus.Served),
        (OrderStatus.Served, OrderStatus.Preparing),
        (OrderStatus.New, OrderStatus.Cancelled),
        (OrderStatus.Preparing, OrderStatus.Cancelled),
    ];

    public static IServiceCollection AddOrderRateLimit(this IServiceCollection services) =>
        services.AddSingleton(PartitionedRateLimiter.Create<string, string>(userId =>
            RateLimitPartition.GetSlidingWindowLimiter(userId, _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromSeconds(10),
                SegmentsPerWindow = 10,
            })));

    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders", async Task<Results<Ok<List<OrderDto>>, NoContent>> (
            ClaimsPrincipal principal, AppDbContext db) =>
        {
            if (await db.Events.Running().Select(e => (int?)e.Id).SingleOrDefaultAsync() is not { } eventId)
            {
                return TypedResults.NoContent();
            }

            var orders = db.Orders.Where(o => o.EventId == eventId);
            if (principal.IsInRole(Roles.Guest))
            {
                var guestId = principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
                orders = orders.Where(o => o.GuestId == guestId);
            }
            return TypedResults.Ok(await orders
                .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
                .Select(o => new OrderDto(o.Id, o.CreatedAt, o.Status, o.Guest.UserName!, o.PlacedBy.UserName!,
                    o.Lines.LeftJoin(db.Products, l => l.ProductId, p => p.Id, (l, p) => new { Line = l, Product = p })
                        .OrderBy(l => l.Line.Id)
                        .Select(l => new OrderLineDto(l.Line.ProductName, l.Line.OptionsText, l.Line.Quantity, l.Line.UnitPriceCents,
                            l.Product!.PictureId, l.Product.Category)).ToList(),
                    o.Lines.Sum(l => l.UnitPriceCents * l.Quantity)))
                .ToListAsync());
        }).RequireAuthorization(policy => policy.RequireRole(Roles.All));

        app.MapPost("/api/orders", async Task<Results<Created<PlacedOrderDto>, Conflict, ValidationProblem, ForbidHttpResult, StatusCodeHttpResult>> (
            PlaceOrderRequest request, ClaimsPrincipal principal, AppDbContext db, PartitionedRateLimiter<string> limiter) =>
        {
            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var earlier = db.Orders.Where(o => o.PlacedById == userId && o.Key == request.Key)
                .Select(o => new PlacedOrderDto(o.Id, o.Lines.Sum(l => l.UnitPriceCents * l.Quantity)));
            if (request.Key != null && await earlier.SingleOrDefaultAsync() is { } repeated)
            {
                return Placed(repeated);
            }
            if (!limiter.AttemptAcquire(userId).IsAcquired)
            {
                return TypedResults.StatusCode(StatusCodes.Status429TooManyRequests);
            }

            var guestId = principal.IsInRole(Roles.Guest) ? request.GuestId ?? userId : request.GuestId;
            if (principal.IsInRole(Roles.Guest) && guestId != userId)
            {
                return TypedResults.Forbid();
            }
            if (await db.Guests().SingleOrDefaultAsync(u => u.Id == guestId) is not { } guest)
            {
                return Invalid("GuestId", "Choose a guest.");
            }

            if (await db.Events.Running().Select(e => (int?)e.Id).SingleOrDefaultAsync() is not { } eventId)
            {
                return TypedResults.Conflict();
            }

            var lines = request.Lines ?? [];
            if (lines.Contains(null!) || lines.Count is < 1 or > MaxItems
                || lines.Any(l => l.Quantity is < 1 or > MaxItems) || lines.Sum(l => l.Quantity) > MaxItems)
            {
                return Invalid("ItemCount", $"An order has 1 to {MaxItems} items.");
            }

            var ids = lines.Select(l => l.ProductId).Distinct().ToList();
            var products = await db.Products.AsNoTracking()
                .Where(p => ids.Contains(p.Id) && !p.IsHidden)
                .Include(p => p.OptionGroups).ThenInclude(g => g.Options)
                .AsSplitQuery()
                .ToDictionaryAsync(p => p.Id);
            if (products.Count < ids.Count)
            {
                return Invalid("ProductUnavailable", "A product is not available.");
            }

            if (products.Values.Any(p => p.Is18Plus) && !guest.Is18Plus)
            {
                return TypedResults.Forbid();
            }

            var order = new Order
            {
                EventId = eventId,
                GuestId = guest.Id,
                PlacedById = userId,
                Status = OrderStatus.New,
                CreatedAt = DateTime.UtcNow,
                Key = request.Key,
            };
            var usage = new Dictionary<int, int>();
            foreach (var line in lines)
            {
                var product = products[line.ProductId];
                var optionIds = line.OptionIds ?? [];
                var options = product.OptionGroups.OrderBy(g => g.Id)
                    .Select(g => g.Options.Where(o => optionIds.Contains(o.Id)).ToList() is [var chosen] ? chosen : null)
                    .ToList();
                if (options.Contains(null) || optionIds.Count != options.Count)
                {
                    return Invalid("OptionInvalid", "Choose exactly one option per group.");
                }

                foreach (var amount in product.StockAmounts.Concat(options.SelectMany(o => o!.StockAmounts)))
                {
                    usage[amount.StockItemId] = usage.GetValueOrDefault(amount.StockItemId) + amount.Amount * line.Quantity;
                }
                order.Lines.Add(new OrderLine
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    OptionsText = string.Join(", ", options.Select(o => o!.Name)),
                    UnitPriceCents = product.PriceCents,
                    Quantity = line.Quantity,
                });
            }

            await using var transaction = await db.Database.BeginTransactionAsync();
            if (!await db.Events
                .FromSql($"SELECT * FROM \"Events\" WHERE \"Id\" = {eventId} AND \"EndedAt\" IS NULL FOR SHARE")
                .AnyAsync())
            {
                return TypedResults.Conflict();
            }
            foreach (var (stockItemId, amount) in usage.OrderBy(u => u.Key))
            {
                await db.StockItems.Where(i => i.Id == stockItemId).ExecuteUpdateAsync(s =>
                    s.SetProperty(i => i.Quantity, i => i.Quantity > amount ? i.Quantity - amount : 0));
            }
            db.Orders.Add(order);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException e) when (e.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: AppDbContext.OrderKeyIndex,
            })
            {
                await transaction.RollbackAsync();
                return Placed(await earlier.SingleAsync());
            }
            await transaction.CommitAsync();

            return Placed(new PlacedOrderDto(order.Id, order.Lines.Sum(l => l.UnitPriceCents * l.Quantity)));
        }).RequireAuthorization(policy => policy.RequireRole(Roles.All));

        app.MapPatch("/api/orders/{id:int}/status", async Task<Results<NoContent, NotFound, Conflict, ValidationProblem>> (
            int id, ChangeStatusRequest request, AppDbContext db) =>
        {
            if (request.Status is not { } to)
            {
                return Invalid("Status", "Choose a status.");
            }

            var running = db.Orders.Where(o => o.Id == id && o.Event.EndedAt == null);
            if (await running.Select(o => (OrderStatus?)o.Status).SingleOrDefaultAsync() is not { } from)
            {
                return TypedResults.NotFound();
            }
            if (!Transitions.Contains((from, to)))
            {
                return TypedResults.Conflict();
            }

            var changed = await running.Where(o => o.Status == from)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, to));
            return changed == 1 ? TypedResults.NoContent() : TypedResults.Conflict();
        }).RequireAuthorization(Policies.Staff);
    }

    private static Created<PlacedOrderDto> Placed(PlacedOrderDto order) =>
        TypedResults.Created($"/api/orders/{order.Id}", order);

    private static ValidationProblem Invalid(string code, string message) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]> { [code] = [message] });
}
