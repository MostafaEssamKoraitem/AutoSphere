static void Check(bool result, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(result))] string? rule = null)
{
    if (!result) throw new InvalidOperationException(rule);
}

Check(new Stock(5, 4).CanReserve(1));
Check(!new Stock(5, 4).CanReserve(2));
Check(!new Stock(1, 1).CanReserve(1));
Check(!new Stock(5, -1).CanReserve(1));
Check(!new Stock(int.MinValue, 1).CanReserve(1));
Check(!new Stock(5, 0).CanReserve(0));
Check(!new Stock(2, 0).CanReserve(-1));
Check(!new Stock(4, 5).CanReserve(1));
Console.WriteLine("8 policy checks passed");
