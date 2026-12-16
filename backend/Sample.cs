internal static class Sample
{
    public static string[] Run()
    {
        var stock = new Stock(5, 4);
        return [stock.CanReserve(1) ? "One kit available" : "Unavailable",
            stock.CanReserve(2) ? "Two kits available" : "Two kits exceed stock"];
    }
}
internal readonly record struct Stock(int OnHand, int Reserved)
{
    public bool CanReserve(int units) =>
        OnHand >= 0 && Reserved >= 0 && Reserved <= OnHand &&
        units > 0 && units <= OnHand - Reserved;
}
