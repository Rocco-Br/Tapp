using System.ComponentModel.DataAnnotations;

namespace Tapp.Api.Data;

public class Option
{
    public int Id { get; set; }

    public int OptionGroupId { get; set; }

    [MaxLength(50)]
    public required string Name { get; set; }

    public List<StockAmount> StockAmounts { get; set; } = [];
}
