using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Tapp.Api.Data;

public class Product
{
    public int Id { get; set; }

    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(500)]
    public string Description { get; set; } = "";

    [MaxLength(50)]
    public required string Category { get; set; }

    public int PriceCents { get; set; }

    public bool Is18Plus { get; set; }

    public bool IsHidden { get; set; }

    public Guid? PictureId { get; set; }

    public List<StockAmount> StockAmounts { get; set; } = [];

    public List<OptionGroup> OptionGroups { get; set; } = [];

    public List<Option>? ChooseOptions(List<int> optionIds)
    {
        var chosen = OptionGroups.OrderBy(g => g.Id)
            .Select(g => g.Options.Where(o => optionIds.Contains(o.Id)).ToList())
            .ToList();
        return optionIds.Count == chosen.Count && chosen.All(options => options.Count == 1)
            ? [.. chosen.Select(options => options[0])]
            : null;
    }
}

public static class ProductQueries
{
    public static IQueryable<Product> LockProduct(this AppDbContext db, int id) =>
        db.Products.FromSql($"SELECT * FROM \"Products\" WHERE \"Id\" = {id} FOR UPDATE");
}
