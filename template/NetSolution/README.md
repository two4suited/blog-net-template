# NetSolution

A .NET 10 solution template with Aspire 13.0 orchestration and optional Cosmos DB support.

## Features

- **.NET 10** with minimal API
- **Aspire 13.0** true single-file `apphost.cs` (no project file needed!)
- **SLNX** solution format
- **Optional Cosmos DB** support with Entity Framework Core
- **Built-in Service Defaults** from Aspire SDK
- **Package directives** with `#:package` syntax
- **Minimal API** endpoints

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker Desktop (for Aspire)
- Aspire CLI (recommended)

### Install the Template

To install this template locally:

```bash
dotnet new install ./
```

### Create a New Solution

#### Without Cosmos DB

```bash
dotnet new netsolution -n MyApp
```

#### With Cosmos DB

```bash
dotnet new netsolution -n MyApp --IncludeCosmos
```

### Run the Application

1. From the solution root, run the apphost:
   ```bash
   cd MyApp
   dotnet run --project apphost.cs
   ```

   Or use the Aspire CLI:
   ```bash
   aspire run
   ```

2. Open the Aspire dashboard (opens automatically at `http://localhost:15888`)

## Project Structure

```
NetSolution/
├── NetSolution.slnx              # Solution file
├── apphost.cs                    # Aspire 13.0 single-file AppHost
└── src/
    ├── NetSolution.Api/          # Minimal API project
    └── NetSolution.Data/         # EF Core (if Cosmos DB enabled)
```

## What's New in Aspire 13.0

This template uses Aspire 13.0 features:

- **Single-file AppHost**: Simplified SDK declaration with `Sdk="Aspire.AppHost.Sdk/13.0.0"`
- **No explicit package references**: The SDK automatically includes `Aspire.Hosting.AppHost`
- **Built-in Service Defaults**: Health checks, observability, and resilience included by default
- **Cleaner project structure**: Reduced boilerplate

## API Endpoints

- `GET /` - Hello World
- `GET /api/health` - Health check
- `GET /health` - Aspire health endpoint
- `GET /alive` - Liveness probe

### With Cosmos DB

- `GET /api/items` - Get all items
- `POST /api/items` - Create a new item

## Customization

### Template Parameters

- `--IncludeCosmos` (bool, default: false) - Include Cosmos DB support

### Modifying the Template

The template uses conditional compilation symbols:
- `<!--#if (IncludeCosmos)-->` ... `<!--#endif-->` for XML files
- `#if (IncludeCosmos)` ... `#endif` for C# files

## Uninstall the Template

```bash
dotnet new uninstall NetSolution.Template
```

## License

MIT
