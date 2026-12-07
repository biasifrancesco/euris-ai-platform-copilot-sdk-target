namespace CoffeeBreak.Api;

public static class Menu
{
    public static IReadOnlyList<Drink> Drinks { get; } =
    [
        new("espresso", "Espresso", 1.20m),
        new("cappuccino", "Cappuccino", 1.80m),
        new("decaffeinato", "Decaffeinato", 1.50m),
    ];

    public static Drink? Find(string? id) =>
        Drinks.FirstOrDefault(d => string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase));
}
