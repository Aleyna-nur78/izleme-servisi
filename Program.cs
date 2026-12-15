var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Servis çalışıyor");

app.MapGet("/health", () => Results.Ok("OK"));

app.MapGet("/debug/hata", () =>
{
	throw new Exception("Sentry test hatası - bilerek üretildi");
});

app.Run();