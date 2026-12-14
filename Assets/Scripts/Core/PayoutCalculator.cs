public static class PayoutCalculator
{
    /// <summary>A spin wins only when every reel shows the same symbol.</summary>
    public static bool IsWin(SymbolData[] line)
    {
        foreach (var symbol in line)
            if (symbol != line[0]) return false;
        return true;
    }

    public static int Payout(SymbolData[] line, int bet) => IsWin(line) ? line[0].Payout * bet : 0;
}
