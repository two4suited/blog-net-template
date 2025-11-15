#:sdk Aspire.AppHost.Sdk@13.0.0
#if (IncludeCosmos)
#:package Aspire.Hosting.Azure.CosmosDB@13.0.0
#pragma warning disable ASPIRECOSMOSDB001
#endif

var builder = DistributedApplication.CreateBuilder(args);

#if (IncludeCosmos)
var cosmosdb = builder.AddAzureCosmosDB("cosmos-db")
    .RunAsPreviewEmulator(emulator => emulator.WithDataExplorer());

var database = cosmosdb.AddCosmosDatabase("database");
var itemsContainer = database.AddContainer("Items", "/Category");

var apiService = builder.AddProject("api", "src/NetSolution.Api/NetSolution.Api.csproj")
    .WithReference(database);
#else
var apiService = builder.AddProject("api", "src/NetSolution.Api/NetSolution.Api.csproj");
#endif

await builder.Build().RunAsync();
