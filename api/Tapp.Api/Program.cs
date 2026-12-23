using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Tapp.Api.Auth;
using Tapp.Api.Data;
using Tapp.Api.Events;
using Tapp.Api.Menu;
using Tapp.Api.Orders;
using Tapp.Api.Products;
using Tapp.Api.Stock;
using Tapp.Api.Users;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddAppAuth();
builder.Services.AddOrderRateLimit();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    await AuthSetup.SeedAsync(scope.ServiceProvider, app.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", async (AppDbContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok() : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));
app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapStockEndpoints();
app.MapProductEndpoints();
app.MapPictureEndpoints();
app.MapEventEndpoints();
app.MapMenuEndpoints();
app.MapOrderEndpoints();

app.Run();

public partial class Program;
