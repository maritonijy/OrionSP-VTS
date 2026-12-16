# Vulcanizing-Shop (Windows Form)

# Requirements

- Visual Studio 2022 or newer with ".NET desktop development" workload
- .NET 10 SDK with the Windows Desktop Runtime
- Windows OS
- NuGet package restore enabled
- SQL Server or LocalDB installed (for database features)

# Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/EchoMagsino/Vulcanizing-Shop.git

# Web app

The new responsive web experience lives in `Orion.Web` and is designed for a vulcanizing and tire shop: overview dashboard, service jobs, inventory, customers, quick actions, and mobile layouts.

Run it from the repository root:

```powershell
dotnet watch run --project Orion.Web\Orion.Web.csproj
```

The web app works immediately with browser-local data. To connect the live Supabase project, follow [`supabase/README.md`](supabase/README.md) and provide the public `anon` key through `Supabase__AnonKey`.
