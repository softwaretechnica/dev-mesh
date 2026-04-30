# dev-mesh

DevMesh is a .NET 10 solution providing a flow studio frontend and a data engine REST API backend.

## Solution Structure

```
dev-mesh/
├── DevMesh.sln
├── README.md
└── src/
    ├── DevMesh.FlowStudio/          # ASP.NET Core MVC web application
    │   ├── Controllers/
    │   │   └── HomeController.cs
    │   ├── Models/
    │   ├── Views/
    │   │   ├── Home/
    │   │   │   ├── Index.cshtml     # Landing page: "DevMesh Flow Studio"
    │   │   │   └── Privacy.cshtml
    │   │   ├── Shared/
    │   │   ├── _ViewImports.cshtml
    │   │   └── _ViewStart.cshtml
    │   ├── wwwroot/
    │   ├── Program.cs
    │   └── DevMesh.FlowStudio.csproj
    └── DevMesh.Src.DataEngine/      # ASP.NET Core Web API
        ├── Controllers/
        │   └── HealthController.cs  # GET /health
        ├── Program.cs
        └── DevMesh.Src.DataEngine.csproj
```

## Projects

### DevMesh.FlowStudio

User-facing ASP.NET Core MVC frontend for interacting with the DevMesh platform.

- **Framework:** .NET 10
- **URL:** `https://localhost:5001` (default)
- **Landing page:** `/` → "DevMesh Flow Studio"

### DevMesh.Src.DataEngine

REST API backend for project/data/RAG operations.

- **Framework:** .NET 10
- **URL:** `https://localhost:7001` (default)
- **Health check:** `GET /health` → `{ "status": "healthy", "service": "DevMesh.Src.DataEngine" }`

## Getting Started

```bash
# Restore all packages
dotnet restore DevMesh.sln

# Build the solution
dotnet build DevMesh.sln

# Run the frontend
dotnet run --project src/DevMesh.FlowStudio

# Run the API
dotnet run --project src/DevMesh.Src.DataEngine
```
