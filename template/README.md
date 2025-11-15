# .NET Solution Template

This is a custom .NET template for creating a complete solution with:
- **.NET 10** with minimal API
- **SLNX** solution file format
- **Aspire 13.0** single-file `apphost.cs` for cloud-native orchestration
- **Optional Cosmos DB** support with Entity Framework Core
- **Built-in service defaults** for observability, health checks, and resilience

## Template Structure

```
template/
├── Template.csproj                    # Template packaging project
└── NetSolution/                       # Template content
    ├── .template.config/
    │   └── template.json              # Template configuration
    ├── NetSolution.slnx               # Solution file
    ├── apphost.cs                     # Single-file Aspire AppHost
    ├── global.json                    # .NET SDK version
    ├── .gitignore
    ├── README.md
    └── src/
        ├── NetSolution.Api/           # Minimal API project
        └── NetSolution.Data/          # EF Core (conditional)
```

## Installing the Template

### From Local Directory

Navigate to the template folder and install:

```bash
cd template
dotnet new install ./NetSolution
```

Or install from the parent directory:

```bash
dotnet new install ./template/NetSolution
```

### From NuGet Package

First, pack the template:

```bash
cd template
dotnet pack
```

Then install the generated `.nupkg` file:

```bash
dotnet new install ./bin/Release/NetSolution.Template.1.0.0.nupkg
```

## Using the Template

### Create a New Solution Without Cosmos DB

```bash
dotnet new netsolution -n MyAwesomeApp
cd MyAwesomeApp
```

### Create a New Solution With Cosmos DB

```bash
dotnet new netsolution -n MyAwesomeApp --IncludeCosmos
cd MyAwesomeApp
```

Or use the short form:

```bash
dotnet new netsolution -n MyAwesomeApp --IncludeCosmos true
```

## Running the Solution

1. Navigate to the AppHost project:
   ```bash
   cd src/MyAwesomeApp.AppHost
   ```

2. Run the Aspire host:
   ```bash
   dotnet run
   ```

3. The Aspire dashboard will open automatically (typically at `https://localhost:15888`)

4. Your API will be available through the dashboard with automatic service discovery

## Template Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `IncludeCosmos` | bool | `false` | Include Cosmos DB support with Data project |

## What Gets Generated

### Base Template (without Cosmos)

- **Solution**: `.slnx` file with API, AppHost, and ServiceDefaults projects
- **API Project**: Minimal API with health endpoints
- **AppHost**: Aspire orchestration configuration
- **ServiceDefaults**: Shared observability, health checks, and resilience handlers

### With Cosmos DB (`--IncludeCosmos`)

Everything above, plus:
- **Data Project**: EF Core DbContext configured for Cosmos DB
- **Entity Models**: Sample `Item` entity
- **API Endpoints**: GET/POST endpoints for items
- **Cosmos Integration**: Configured in AppHost and referenced in API

## Customizing the Template

### Modifying Template Content

1. Edit files in `NetSolution/` folder
2. Use conditional compilation for optional features:
   - C# files: `#if (IncludeCosmos)` ... `#endif`
   - XML/Project files: `<!--#if (IncludeCosmos)-->` ... `<!--#endif-->`

### Adding New Parameters

Edit `.template.config/template.json` and add to the `symbols` section:

```json
{
  "symbols": {
    "YourParameter": {
      "type": "parameter",
      "datatype": "bool",
      "defaultValue": "false",
      "displayName": "Your Feature",
      "description": "Description of your feature"
    }
  }
}
```

### Excluding Files Conditionally

Add to the `sources` section in `template.json`:

```json
{
  "sources": [
    {
      "modifiers": [
        {
          "condition": "(!YourParameter)",
          "exclude": [
            "path/to/exclude/**/*"
          ]
        }
      ]
    }
  ]
}
```

## Publishing the Template

### To NuGet.org

1. Pack the template:
   ```bash
   dotnet pack
   ```

2. Push to NuGet:
   ```bash
   dotnet nuget push ./bin/Release/NetSolution.Template.1.0.0.nupkg --api-key YOUR_API_KEY --source https://api.nuget.org/v3/index.json
   ```

### To Private Feed

```bash
dotnet nuget push ./bin/Release/NetSolution.Template.1.0.0.nupkg --source https://your-feed-url
```

## Uninstalling the Template

```bash
dotnet new uninstall NetSolution.Template
```

Or if installed from directory:

```bash
dotnet new uninstall /full/path/to/template/NetSolution
```

## Testing the Template

### List Installed Templates

```bash
dotnet new list
```

Look for "netsolution" in the output.

### View Template Details

```bash
dotnet new netsolution --help
```

### Create Test Instance

```bash
mkdir test-output
cd test-output
dotnet new netsolution -n TestApp --IncludeCosmos
cd TestApp/src/TestApp.AppHost
dotnet run
```

## Troubleshooting

### Template Not Found After Installation

Try using the full path:
```bash
dotnet new install /full/path/to/template/NetSolution
```

### Conditional Content Not Working

- For C# files: Use `#if (ParameterName)` (no quotes)
- For XML files: Use `<!--#if (ParameterName)-->`
- Ensure parameter names match exactly (case-sensitive)

### Package Errors

Clear NuGet cache:
```bash
dotnet nuget locals all --clear
```

## Learn More

- [Custom templates for dotnet new](https://learn.microsoft.com/en-us/dotnet/core/tools/custom-templates)
- [.NET Aspire Documentation](https://learn.microsoft.com/en-us/dotnet/aspire/)
- [Cosmos DB with EF Core](https://learn.microsoft.com/en-us/ef/core/providers/cosmos/)

## License

MIT
