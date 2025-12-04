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

app.UseHttpsRedirection();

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

app.MapGet("/coffees", () =>
{
    var coffees = new[]
    {
        new Coffee(1, "Espresso", "Strong black coffee", 2.50m),
        new Coffee(2, "Cappuccino", "Espresso with steamed milk and foam", 3.50m),
        new Coffee(3, "Latte", "Espresso with steamed milk", 4.00m),
        new Coffee(4, "Americano", "Espresso with hot water", 3.00m),
        new Coffee(5, "Mocha", "Espresso with chocolate and steamed milk", 4.50m)
    };
    return coffees;
})
.WithName("GetCoffees");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

record Coffee(int Id, string Name, string Description, decimal Price);
