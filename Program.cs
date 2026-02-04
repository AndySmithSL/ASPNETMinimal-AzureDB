using ASPNETMinimal_AzureDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();

builder.Services.AddDbContext<FreeSqlDb5759247Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    
// Set the JSON serializer options
builder.Services.Configure<JsonOptions>(options =>
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/units", async (FreeSqlDb5759247Context db) =>
    await db.Units.ToListAsync());

app.MapGet("/units/{id}", async (int id, FreeSqlDb5759247Context db) =>
            await db.Units
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync());

app.MapPost("/units", async (Unit unit, FreeSqlDb5759247Context db) =>
{
    db.Units.Add(unit);
    await db.SaveChangesAsync();

    return Results.Created($"/units/{unit.Id}", new
    {
        unit.Id,
        unit.Name,
        unit.Type
    });
});

app.MapPut("/units/{id}", async (int id, Unit inputUnit, FreeSqlDb5759247Context db) =>
{
    var unit = await db.Units.FindAsync(id);

    if (unit is null) return Results.NotFound();

    unit.Name = inputUnit.Name;
    unit.Type = inputUnit.Type;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/units/{id}", async (int id, FreeSqlDb5759247Context db) =>
{
    if (await db.Units.FindAsync(id) is Unit unit)
    {
        db.Units.Remove(unit);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    return Results.NotFound();
});

app.Run();
