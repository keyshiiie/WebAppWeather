using WebAppWeather.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddScoped<IGeoCoordinetesService, GeoCoordinatesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Json(new { message = "Задан пустой запрос." }));
app.MapGet("/version", () => Results.Json(new {message = "Версия 0.1" }));

app.Run();
