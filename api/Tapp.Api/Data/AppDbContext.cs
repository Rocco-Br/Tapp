using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Tapp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<StockItem> StockItems => Set<StockItem>();

    public DbSet<StockLogEntry> StockLogs => Set<StockLogEntry>();

    public DbSet<Product> Products => Set<Product>();
}
