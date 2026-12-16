using System.ComponentModel.DataAnnotations;

namespace Tapp.Api.Data;

public class OptionGroup
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [MaxLength(50)]
    public required string Name { get; set; }

    public List<Option> Options { get; set; } = [];
}
