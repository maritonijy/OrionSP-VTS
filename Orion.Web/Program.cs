var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var supabaseUrl = builder.Configuration["Supabase:Url"]
    ?? "https://mjextgwokakkcarrvqaw.supabase.co";
var supabaseAnonKey = builder.Configuration["Supabase:AnonKey"] ?? string.Empty;

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/config", () => Results.Ok(new
{
    supabaseUrl,
    supabaseAnonKey,
    connected = !string.IsNullOrWhiteSpace(supabaseAnonKey)
}));

app.MapFallbackToFile("index.html");

app.Run();
