namespace Financial_Calculator_CSCB532.Classes;

public sealed class RefinanceResult
{
    public decimal OldPayment { get; init; }
    public decimal NewPayment { get; init; }
    public decimal MonthlySavings { get; init; }
    public decimal RefinanceFees { get; init; }
    public int BreakEvenMonths { get; init; }
    public int ElapsedMonths { get; init; }
    public int RemainingMonths { get; init; }
    public decimal LifetimeSavings { get; init; }
}