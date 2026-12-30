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

The responsive POS frontend lives in `Orion.Web` and is designed for a vulcanizing and tire shop: overview dashboard, service jobs, inventory, customers, quick actions, and mobile layouts.

Run it locally with Node.js:

```powershell
cd Orion.Web
npm install
npm run dev
```

Create a production bundle with `npm run build`. Netlify is configured through [`netlify.toml`](netlify.toml) to use `Orion.Web` as its base, run `npm run build`, and publish `dist`.

The frontend works immediately with browser-local data. To connect the live Supabase project, add `VITE_SUPABASE_URL` and `VITE_SUPABASE_ANON_KEY` in Netlify environment variables, then follow [`supabase/README.md`](supabase/README.md).
