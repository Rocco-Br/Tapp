using Tapp.Api.Data;

namespace Tapp.Api.Tests;

public class OrderRuleTests
{
    private static readonly Product Cola = new()
    {
        Id = 1,
        Name = "Cola",
        Category = "Fris",
        PriceCents = 250,
        OptionGroups =
        [
            new OptionGroup { Id = 2, Name = "Maat", Options = [new Option { Id = 21, Name = "Groot" }] },
            new OptionGroup { Id = 1, Name = "Type", Options = [new Option { Id = 11, Name = "Zero" }, new Option { Id = 12, Name = "Normaal" }] },
        ],
    };

    [Fact]
    public void Choose_options_returns_one_option_per_group_in_group_order() =>
        Assert.Equal(["Zero", "Groot"], Cola.ChooseOptions([21, 11])!.Select(o => o.Name));

    [Theory]
    [InlineData]
    [InlineData(11)]
    [InlineData(11, 11)]
    [InlineData(11, 12)]
    [InlineData(11, 12, 21)]
    [InlineData(11, 21, 99)]
    public void Choose_options_refuses_anything_but_one_per_group(params int[] optionIds) =>
        Assert.Null(Cola.ChooseOptions([.. optionIds]));

    [Fact]
    public void Add_line_copies_the_product_and_counts_in_the_total()
    {
        var order = new Order { GuestId = "guest", PlacedById = "guest" };

        order.AddLine(Cola, Cola.ChooseOptions([11, 21])!, 2);
        order.AddLine(new Product { Id = 3, Name = "Chips", Category = "Snacks", PriceCents = 100 }, [], 1);

        Assert.Equal(600, order.TotalCents);
        Assert.Equal(("Cola", "Zero, Groot", 250, 2),
            (order.Lines[0].ProductName, order.Lines[0].OptionsText, order.Lines[0].UnitPriceCents, order.Lines[0].Quantity));
    }
}
