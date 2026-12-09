namespace CoffeeBreak.Api;

public sealed class OrderStore
{
    private readonly List<Order> _orders = [];
    private readonly Lock _lock = new();

    public Order Add(Drink drink, int quantity)
    {
        var order = new Order(Guid.NewGuid(), drink.Id, drink.Name, quantity, drink.Price * quantity, DateTimeOffset.UtcNow);
        lock (_lock)
        {
            _orders.Add(order);
        }

        return order;
    }

    public IReadOnlyList<Order> GetAll()
    {
        lock (_lock)
        {
            return [.. _orders];
        }
    }
}
