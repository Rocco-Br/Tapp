using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tapp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public const string RunningEventIndex = "IX_Events_Running";

    public const string OrderKeyIndex = "IX_Orders_PlacedById_Key";

    public DbSet<StockItem> StockItems => Set<StockItem>();

    public DbSet<StockLogEntry> StockLogs => Set<StockLogEntry>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductPicture> ProductPictures => Set<ProductPicture>();

    public DbSet<OptionGroup> OptionGroups => Set<OptionGroup>();

    public DbSet<Option> Options => Set<Option>();

    public DbSet<Event> Events => Set<Event>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Product>().OwnsMany(p => p.StockAmounts, a => StockUsage(a, "ProductStockAmounts"));
        builder.Entity<Product>().HasOne<ProductPicture>().WithOne().HasForeignKey<Product>(p => p.PictureId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Option>().OwnsMany(o => o.StockAmounts, a => StockUsage(a, "OptionStockAmounts"));
        builder.Entity<Event>().HasIndex(e => e.EndedAt, RunningEventIndex)
            .IsUnique().AreNullsDistinct(false).HasFilter("\"EndedAt\" IS NULL");
        builder.Entity<Order>(order =>
        {
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            order.HasOne(o => o.Event).WithMany().OnDelete(DeleteBehavior.Restrict);
            order.HasOne(o => o.Guest).WithMany().OnDelete(DeleteBehavior.Restrict);
            order.HasOne(o => o.PlacedBy).WithMany().OnDelete(DeleteBehavior.Restrict);
            order.HasIndex(o => new { o.EventId, o.Status });
            order.HasIndex(o => new { o.PlacedById, o.Key }, OrderKeyIndex).IsUnique();
        });
    }

    private static void StockUsage<TOwner>(OwnedNavigationBuilder<TOwner, StockAmount> amount, string table)
        where TOwner : class
    {
        amount.ToTable(table);
        amount.HasOne<StockItem>().WithMany().HasForeignKey(a => a.StockItemId).OnDelete(DeleteBehavior.Restrict);
    }
}
