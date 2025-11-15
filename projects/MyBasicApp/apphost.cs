#:sdk Aspire.AppHost.Sdk@13.0.0

var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject("api", "src/MyBasicApp.Api/MyBasicApp.Api.csproj");

await builder.Build().RunAsync();
