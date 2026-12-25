var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Information);
builder.WebHost.UseSentry(o =>
{
	o.Dsn = builder.Configuration["Sentry:Dsn"];
	o.Environment = "production";
	o.TracesSampleRate = 1.0;
	o.SendDefaultPii = false;
});

var app = builder.Build();

app.Logger.LogInformation("Izleme Servisi başlatıldı.");

app.MapGet("/", () => "Servis çalışıyor");

app.MapMethods("/health", new[] { "GET", "HEAD" }, () =>
{
	app.Logger.LogInformation("Health kontrolü gerçekleştirildi.");
	return Results.Ok("OK");
});

app.MapGet("/debug/hata", () =>
{
	app.Logger.LogError("Sentry test hatası oluşturuluyor.");
	throw new Exception("Sentry test hatası - bilerek üretildi");
});

app.MapGet("/debug/hata2", () =>
{
	app.Logger.LogError("Planlı tatbikat hatası oluşturuluyor.");
	throw new InvalidOperationException("Planlı tatbikat hatası - bilerek üretildi");
});
app.MapGet("/debug/hata3", () =>
{
	app.Logger.LogError("Üçüncü hata oluşturuldu");
	throw new InvalidOperationException("Üçüncü tatbikat hatası - bilerek üretildi");
});
app.MapGet("/debug/hata4", () =>
{
	app.Logger.LogError("Dördüncü hata oluşturuldu");
	throw new InvalidOperationException("Dördüncü tatbikat hatası - bilerek üretildi");
});
app.MapGet("/debug/hata5", () =>
{
	app.Logger.LogError("Beşinci hata oluşturuldu");
	throw new InvalidOperationException("Beşinci tatbikat hatası - bilerek üretildi");
});
app.MapGet("/debug/hata6", () =>
{
	app.Logger.LogError("Altıncı hata oluşturuldu");
	throw new InvalidOperationException("Altıncı tatbikat hatası - bilerek üretildi");
});
app.Run();