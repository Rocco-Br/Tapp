using System.ComponentModel.DataAnnotations;

namespace Tapp.Api.Data;

public class StockLogEntry
{
    public int Id { get; set; }

    public int StockItemId { get; set; }

    public StockItem StockItem { get; set; } = null!;

    public int Delta { get; set; }

    [MaxLength(200)]
    public required string Reason { get; set; }

    [MaxLength(256)]
    public required string User { get; set; }

    public DateTime At { get; set; }
}
