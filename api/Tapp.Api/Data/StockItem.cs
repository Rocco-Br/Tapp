using System.ComponentModel.DataAnnotations;

namespace Tapp.Api.Data;

public class StockItem
{
    public int Id { get; set; }

    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(50)]
    public required string Unit { get; set; }

    public int Quantity { get; set; }

    public int LowAt { get; set; } = 5;
}
