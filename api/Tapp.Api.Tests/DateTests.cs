using System.Text.Json;
using Tapp.Api.Data;

namespace Tapp.Api.Tests;

public class DateTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static async Task<List<string>> Dates(HttpClient client, string path)
    {
        var json = JsonDocument.Parse(await client.GetStringAsync(path)).RootElement;
        var items = json.ValueKind == JsonValueKind.Array ? [.. json.EnumerateArray()] : new List<JsonElement> { json };
        return [.. items.SelectMany(i => i.EnumerateObject())
            .Where(p => p.Name.EndsWith("at", StringComparison.OrdinalIgnoreCase) && p.Value.ValueKind == JsonValueKind.String)
            .Select(p => p.Value.GetString()!)];
    }

    [Fact]
    public async Task Dates_are_returned_as_utc_with_z()
    {
        var item = await api.InDb(async db =>
        {
            var at = new DateTime(2026, 12, 16, 20, 38, 0, DateTimeKind.Utc);
            db.Events.Add(new Event { Name = "Vorig", StartedAt = at.AddDays(-7), EndedAt = at.AddDays(-6) });
            db.Events.Add(new Event { Name = "Feest", StartedAt = at });
            var stock = new StockItem { Name = "Bier", Unit = "fles", Quantity = 1 };
            db.StockItems.Add(stock);
            db.StockLogs.Add(new StockLogEntry { StockItem = stock, Delta = 1, Reason = "Inkoop", User = "admin", At = at });
            await db.SaveChangesAsync();
            return stock;
        });
        var client = await api.LoginAsAdmin();

        List<string> dates =
        [
            .. await Dates(client, "/api/events/current"),
            .. await Dates(client, "/api/events"),
            .. await Dates(client, $"/api/stock/{item.Id}/log"),
        ];

        Assert.Equal(["2026-12-16T20:38:00Z", "2026-12-09T20:38:00Z", "2026-12-10T20:38:00Z", "2026-12-16T20:38:00Z"], dates);
    }
}
