using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Tapp.Api.Data;

[JsonConverter(typeof(JsonStringEnumConverter<OrderStatus>))]
public enum OrderStatus
{
    New,
    Preparing,
    Served,
    Cancelled,
}

public class Order
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public Event Event { get; set; } = null!;

    [MaxLength(450)]
    public required string GuestId { get; set; }

    public AppUser Guest { get; set; } = null!;

    [MaxLength(450)]
    public required string PlacedById { get; set; }

    public AppUser PlacedBy { get; set; } = null!;

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? Key { get; set; }

    public List<OrderLine> Lines { get; set; } = [];
}

public class OrderLine
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [MaxLength(100)]
    public required string ProductName { get; set; }

    public string OptionsText { get; set; } = "";

    public int UnitPriceCents { get; set; }

    public int Quantity { get; set; }
}
