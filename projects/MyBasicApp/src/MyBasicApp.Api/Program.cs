
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();


var app = builder.Build();

app.MapDefaultEndpoints();

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/health", () => Results.Ok(new { status = "healthy" }));


app.Run();
