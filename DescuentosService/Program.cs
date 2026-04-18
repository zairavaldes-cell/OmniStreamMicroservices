var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();
app.MapGet("/", () => "Microservicio de descuentos activo 🚀");
app.MapGet("/descuento", (double precio, string tipo) =>
{
    double descuento = 0;

    if (tipo.ToUpper() == "VIP")
        descuento = precio * 0.2;
    else if (tipo.ToUpper() == "REGULAR")
        descuento = precio * 0.1;
    else
        descuento = 0;

    double precioFinal = precio - descuento;

    return Results.Ok(new
    {
        PrecioOriginal = precio,
        Tipo = tipo,
        Descuento = descuento,
        PrecioFinal = precioFinal
    });
});

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

