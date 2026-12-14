using System.ComponentModel.DataAnnotations;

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

    public List<StockAmount> StockAmounts { get; set; } = [];

    public List<OptionGroup> OptionGroups { get; set; } = [];
}
