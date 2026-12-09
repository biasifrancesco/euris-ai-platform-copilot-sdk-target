using System.Collections.Concurrent;

namespace CoffeeBreak.Api;

public sealed class OrderStore
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public Order Add(Drink drink, int quantity)
    {
        var order = new Order(
            Guid.NewGuid(),
            drink.Id,
            drink.Name,
            quantity,
            drink.Price * quantity,
            DateTimeOffset.UtcNow);
        _orders[order.Id] = order;
        return order;
    }
}
