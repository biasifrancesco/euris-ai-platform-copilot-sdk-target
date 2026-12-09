using CoffeeBreak.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<OrderStore>();

var app = builder.Build();

app.MapGet("/menu", () => Menu.Drinks);

app.MapGet("/orders", (OrderStore store) => store.GetAll());

app.MapPost("/orders", (CreateOrderRequest request, OrderStore store) =>
{
    var drink = Menu.Drinks.FirstOrDefault(d => string.Equals(d.Id, request.DrinkId, StringComparison.Ordinal));
    if (drink is null)
    {
        return Results.Problem(
            title: "Bevanda sconosciuta",
            detail: $"Nessuna bevanda con drinkId '{request.DrinkId}'.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var quantity = request.Quantity ?? 1;
    if (quantity < 1)
    {
        return Results.Problem(
            title: "Quantità non valida",
            detail: "La quantità deve essere almeno 1.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var order = store.Add(drink, quantity);
    return Results.Created($"/orders/{order.Id}", order);
});

app.Run();
