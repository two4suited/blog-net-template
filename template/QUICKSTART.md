# Quick Start Guide

## Install the Template

```bash
cd template
dotnet new install ./NetSolution
```

**If you've already installed the template and want to update it:**
```bash
dotnet new install ./NetSolution --force
```

## Create Your First Projects

### Create a project WITHOUT Cosmos DB
```bash
cd projects
dotnet new netsolution -n MyBasicApp
cd MyBasicApp
aspire run
```

### Create a project WITH Cosmos DB
```bash
cd projects
dotnet new netsolution -n MyCosmosApp --IncludeCosmos
cd MyCosmosApp
aspire run
```

## What You Get

✅ .NET 10 Solution with SLNX format  
✅ Aspire 13.0 single-file AppHost  
✅ Minimal API with health endpoints  
✅ Built-in service defaults (observability, resilience)  
✅ OpenTelemetry tracing and metrics  
✅ Optional Cosmos DB with EF Core  

## Aspire 13.0 Benefits

🚀 **Single-file AppHost** - Just `apphost.cs`, no project file!  
🎯 **Package directives** - Use `#:package` to declare dependencies  
📦 **SDK directives** - Declare SDK version with `#:sdk`  
🔧 **Built-in defaults** - Service discovery, health checks, and telemetry included  
⚡ **Fast iteration** - Edit and run immediately, perfect for prototypes  

## Next Steps

1. Open Aspire dashboard (opens automatically)
2. Explore your API endpoints
3. View telemetry and logs
4. Add more services to AppHost
5. Deploy to Azure with `aspire deploy`

## Package and Share

```bash
cd template
dotnet pack
# Creates: bin/Release/NetSolution.Template.1.0.0.nupkg
```

Install from package:
```bash
dotnet new install ./bin/Release/NetSolution.Template.1.0.0.nupkg
```

## Uninstall

```bash
dotnet new uninstall NetSolution.Template
```

Happy coding with Aspire 13.0! 🚀
