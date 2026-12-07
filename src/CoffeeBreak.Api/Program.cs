using CoffeeBreak.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<OrderStore>();

var app = builder.Build();

app.MapGet("/menu", () => Menu.Drinks);

app.MapPost("/orders", (CreateOrderRequest request, OrderStore store) =>
{
    var drink = Menu.Find(request.DrinkId);
    if (drink is null)
    {
        return Results.Problem(
            title: "Bevanda sconosciuta",
            detail: $"Nessuna bevanda con id '{request.DrinkId}'.",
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

app.MapGet("/orders/{id:guid}", (Guid id, OrderStore store) =>
    store.Find(id) is { } order ? Results.Ok(order) : Results.NotFound());

app.Run();
