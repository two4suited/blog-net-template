#if (IncludeCosmos)
using Microsoft.EntityFrameworkCore;
#endif

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

#if (IncludeCosmos)
builder.AddCosmosDbContext<NetSolution.Data.AppDbContext>("database");
#endif

var app = builder.Build();

app.MapDefaultEndpoints();

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/health", () => Results.Ok(new { status = "healthy" }));

#if (IncludeCosmos)
app.MapGet("/api/items", async (NetSolution.Data.AppDbContext db) =>
{
    var items = await db.Items.ToListAsync();
    return Results.Ok(items);
});

app.MapPost("/api/items", async (NetSolution.Data.Item item, NetSolution.Data.AppDbContext db) =>
{
    db.Items.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/api/items/{item.Id}", item);
});
#endif

app.Run();
