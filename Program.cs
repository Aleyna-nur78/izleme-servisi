var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseSentry(o =>
{
	o.Dsn = builder.Configuration["Sentry:Dsn"];
	o.Environment = "production";
	o.TracesSampleRate = 1.0;
	o.SendDefaultPii = false;
});

var app = builder.Build();

app.MapGet("/", () => "Servis çalışıyor");

app.MapMethods("/health", new[] { "GET", "HEAD" },
	() => Results.Ok("OK"));

app.MapGet("/debug/hata", () =>
{
	throw new Exception("Sentry test hatası - bilerek üretildi");
});

app.Run();