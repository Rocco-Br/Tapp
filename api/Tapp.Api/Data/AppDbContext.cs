using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Tapp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public const string RunningEventIndex = "IX_Events_Running";

    public DbSet<StockItem> StockItems => Set<StockItem>();

    public DbSet<StockLogEntry> StockLogs => Set<StockLogEntry>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<OptionGroup> OptionGroups => Set<OptionGroup>();

    public DbSet<Option> Options => Set<Option>();

    public DbSet<Event> Events => Set<Event>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Product>().OwnsMany(p => p.StockAmounts, a => StockUsage(a, "ProductStockAmounts"));
        builder.Entity<Option>().OwnsMany(o => o.StockAmounts, a => StockUsage(a, "OptionStockAmounts"));
        builder.Entity<Event>().HasIndex(e => e.EndedAt, RunningEventIndex)
            .IsUnique().AreNullsDistinct(false).HasFilter("\"EndedAt\" IS NULL");
    }

    private static void StockUsage<TOwner>(OwnedNavigationBuilder<TOwner, StockAmount> amount, string table)
        where TOwner : class
    {
        amount.ToTable(table);
        amount.HasOne<StockItem>().WithMany().HasForeignKey(a => a.StockItemId).OnDelete(DeleteBehavior.Restrict);
    }
}
