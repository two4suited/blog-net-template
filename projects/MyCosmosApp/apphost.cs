#:sdk Aspire.AppHost.Sdk@13.0.0
#:package Aspire.Hosting.Azure.CosmosDB@13.0.0
#pragma warning disable ASPIRECOSMOSDB001

var builder = DistributedApplication.CreateBuilder(args);

var cosmosdb = builder.AddAzureCosmosDB("cosmos-db")
    .RunAsPreviewEmulator(emulator => emulator.WithDataExplorer());

var database = cosmosdb.AddCosmosDatabase("database");
var itemsContainer = database.AddContainer("Items", "/Category");

var apiService = builder.AddProject("api", "src/MyCosmosApp.Api/MyCosmosApp.Api.csproj")
    .WithReference(database);

await builder.Build().RunAsync();
