using CoffeeBreak.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<OrderStore>();

var app = builder.Build();

app.MapGet("/menu", () => Menu.Drinks);

app.MapPost("/orders", (CreateOrderRequest request, OrderStore store) =>
{
    var drink = Menu.Drinks.FirstOrDefault(d => d.Id == request.DrinkId);
    if (drink is null)
    {
        return Results.BadRequest(new { error = $"Bevanda sconosciuta: '{request.DrinkId}'." });
    }

    var quantity = request.Quantity ?? 1;
    if (quantity < 1)
    {
        return Results.BadRequest(new { error = "La quantità deve essere almeno 1." });
    }

    var order = store.Add(drink, quantity);
    return Results.Created($"/orders/{order.Id}", order);
});

app.Run();
