# Supabase setup

The web app uses this Supabase project:

`https://mjextgwokakkcarrvqaw.supabase.co`

## 1. Create the relationship tables

Open the Supabase SQL Editor, paste [`schema.sql`](schema.sql), and run it.

The relationship is:

`customers (1) → vehicles (many) → service_jobs (many)`

Jobs can also consume stock through the `service_job_items` join table:

`service_jobs (many) ↔ inventory_items (many)`

## 2. Configure the web app

Copy the project’s public `anon` key from Supabase Project Settings → API, then set it in the terminal before starting the app:

```powershell
$env:Supabase__Url = "https://mjextgwokakkcarrvqaw.supabase.co"
$env:Supabase__AnonKey = "YOUR_PUBLIC_ANON_KEY"
dotnet watch run --project Orion.Web\Orion.Web.csproj
```

Use only the public `anon` key in the web app. Never put the `service_role` key in browser code or source control.
