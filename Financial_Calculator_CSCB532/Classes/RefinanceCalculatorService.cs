namespace Financial_Calculator_CSCB532.Classes;

public sealed class RefinanceCalculatorService
{
    public RefinanceResult Calculate(RefinanceInputModel input, int currentYear)
    {
        if (input.CurrentLoanAmount is null || input.CurrentInterestRatePercent is null ||
            input.CurrentTermMonths is null || input.OriginationYear is null ||
            input.NewLoanAmount is null || input.NewInterestRatePercent is null ||
            input.NewTermMonths is null || input.RefinanceFees is null)
        {
            throw new ArgumentException("Missing required fields.");
        }

        var elapsedMonths = (currentYear - input.OriginationYear.Value) * 12;
        if (elapsedMonths < 0) elapsedMonths = 0;

        var remainingMonths = input.CurrentTermMonths.Value - elapsedMonths;
        if (remainingMonths < 0) remainingMonths = 0;
        if (remainingMonths > input.CurrentTermMonths.Value) remainingMonths = input.CurrentTermMonths.Value;

        var oldPayment = ComputeAnnuityPayment(
            input.CurrentLoanAmount.Value,
            input.CurrentInterestRatePercent.Value,
            input.CurrentTermMonths.Value);

        var newPayment = ComputeAnnuityPayment(
            input.NewLoanAmount.Value,
            input.NewInterestRatePercent.Value,
            input.NewTermMonths.Value);

        var monthlySavings = oldPayment - newPayment;
        var fees = input.RefinanceFees.Value;

        int breakEvenMonths = 0;
        if (monthlySavings > 0 && fees > 0)
            breakEvenMonths = (int)Math.Ceiling((double)(fees / monthlySavings));

        var lifetimeSavings = (monthlySavings * remainingMonths) - fees;

        return new RefinanceResult
        {
            OldPayment = oldPayment,
            NewPayment = newPayment,
            MonthlySavings = monthlySavings,
            RefinanceFees = fees,
            BreakEvenMonths = breakEvenMonths,
            ElapsedMonths = elapsedMonths,
            RemainingMonths = remainingMonths,
            LifetimeSavings = lifetimeSavings
        };
    }

    public decimal ComputeAnnuityPayment(decimal principal, decimal annualRatePercent, int months)
    {
        if (months <= 0) throw new ArgumentOutOfRangeException(nameof(months));

        double r = (double)(annualRatePercent / 100m / 12m);
        if (r == 0) return principal / months;

        double pow = Math.Pow(1 + r, months);
        double factor = r * pow / (pow - 1);

        return principal * (decimal)factor;
    }
}
