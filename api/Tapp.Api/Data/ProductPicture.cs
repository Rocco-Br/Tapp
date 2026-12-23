using System.ComponentModel.DataAnnotations;

namespace Tapp.Api.Data;

public class ProductPicture
{
    public Guid Id { get; set; }

    [MaxLength(50)]
    public required string ContentType { get; set; }

    public required byte[] Bytes { get; set; }
}
