using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Tapp.Api.Data;

[JsonConverter(typeof(JsonStringEnumConverter<OrderStatus>))]
public enum OrderStatus
{
    New,
    Preparing,
    Served,
    Cancelled,
}

public class Order
{
    private static readonly HashSet<(OrderStatus From, OrderStatus To)> Transitions =
    [
        (OrderStatus.New, OrderStatus.Preparing),
        (OrderStatus.Preparing, OrderStatus.New),
        (OrderStatus.Preparing, OrderStatus.Served),
        (OrderStatus.Served, OrderStatus.Preparing),
        (OrderStatus.New, OrderStatus.Cancelled),
        (OrderStatus.Preparing, OrderStatus.Cancelled),
    ];

    public int Id { get; set; }

    public int EventId { get; set; }

    public Event Event { get; set; } = null!;

    [MaxLength(450)]
    public required string GuestId { get; set; }

    public AppUser Guest { get; set; } = null!;

    [MaxLength(450)]
    public required string PlacedById { get; set; }

    public AppUser PlacedBy { get; set; } = null!;

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? Key { get; set; }

    public List<OrderLine> Lines { get; set; } = [];

    // 0 when Lines is not loaded, so a query has to sum the lines itself
    public int TotalCents => Lines.Sum(l => l.UnitPriceCents * l.Quantity);

    public bool CanChangeTo(OrderStatus status) => Transitions.Contains((Status, status));

    public void AddLine(Product product, List<Option> options, int quantity) => Lines.Add(new OrderLine
    {
        ProductId = product.Id,
        ProductName = product.Name,
        OptionsText = string.Join(", ", options.Select(o => o.Name)),
        UnitPriceCents = product.PriceCents,
        Quantity = quantity,
    });
}

public class OrderLine
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [MaxLength(100)]
    public required string ProductName { get; set; }

    public string OptionsText { get; set; } = "";

    public int UnitPriceCents { get; set; }

    public int Quantity { get; set; }
}
