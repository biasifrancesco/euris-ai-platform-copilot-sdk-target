namespace CoffeeBreak.Api;

public static class Menu
{
    public static IReadOnlyList<Drink> Drinks { get; } =
    [
        new("espresso", "Espresso", 1.20m),
        new("cappuccino", "Cappuccino", 1.60m),
        new("decaffeinato", "Decaffeinato", 1.40m),
    ];
}
