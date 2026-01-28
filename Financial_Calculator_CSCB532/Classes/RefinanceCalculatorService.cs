using System;

namespace Financial_Calculator_CSCB532.Classes;

/// <summary>
/// Сервизен клас (business logic), който изчислява ключовите показатели за рефинансиране:
/// месечни вноски по анюитетна схема, спестявания, период на възвръщаемост и общо спестяване.
/// Логиката е отделена от UI, за да се тества лесно с unit тестове.
/// </summary>
public sealed class RefinanceCalculatorService
{
    /// <summary>
    /// Изчислява резултатите за рефинансиране на база входния модел и текуща година.
    /// </summary>
    /// <param name="input">Входни данни за текущия и новия кредит.</param>
    /// <param name="currentYear">Текуща година (подава се отвън, за да е детерминирано при тестове).</param>
    /// <returns>Обект с изчислените резултати за визуализация.</returns>
    /// <exception cref="ArgumentException">
    /// Хвърля се при липсващи или невалидни входни данни (например null стойности).
    /// </exception>
    public RefinanceResult Calculate(RefinanceInputModel input, int currentYear)
    {
        if (input.CurrentLoanAmount is null ||
            input.CurrentInterestRatePercent is null ||
            input.CurrentTermMonths is null ||
            input.OriginationYear is null ||
            input.NewLoanAmount is null ||
            input.NewInterestRatePercent is null ||
            input.NewTermMonths is null ||
            input.RefinanceFees is null)
        {
            throw new ArgumentException("Missing required fields.");
        }
        
        int elapsedMonths = (currentYear - input.OriginationYear.Value) * 12;
        if (elapsedMonths < 0) elapsedMonths = 0;
        
        int remainingMonths = input.CurrentTermMonths.Value - elapsedMonths;
        if (remainingMonths < 0) remainingMonths = 0;
        if (remainingMonths > input.CurrentTermMonths.Value) remainingMonths = input.CurrentTermMonths.Value;

        decimal oldPayment = ComputeAnnuityPayment(
            input.CurrentLoanAmount.Value,
            input.CurrentInterestRatePercent.Value,
            input.CurrentTermMonths.Value);

        decimal newPayment = ComputeAnnuityPayment(
            input.NewLoanAmount.Value,
            input.NewInterestRatePercent.Value,
            input.NewTermMonths.Value);

        decimal monthlySavings = oldPayment - newPayment;
        
        int breakEvenMonths = 0;
        if (monthlySavings > 0 && input.RefinanceFees.Value > 0)
        {
            breakEvenMonths = (int)Math.Ceiling((double)(input.RefinanceFees.Value / monthlySavings));
        }

        decimal lifetimeSavings = (monthlySavings * remainingMonths) - input.RefinanceFees.Value;

        return new RefinanceResult
        {
            OldPayment = oldPayment,
            NewPayment = newPayment,
            MonthlySavings = monthlySavings,
            RefinanceFees = input.RefinanceFees.Value,
            BreakEvenMonths = breakEvenMonths,
            ElapsedMonths = elapsedMonths,
            RemainingMonths = remainingMonths,
            LifetimeSavings = lifetimeSavings
        };
    }

    /// <summary>
    /// Изчислява анюитетна месечна вноска по кредит.
    /// Формула:
    /// A = P * (r(1+r)^n) / ((1+r)^n - 1)
    /// където r е месечната лихва, n е брой месеци.
    /// При 0% лихва връща P/n.
    /// </summary>
    /// <param name="principal">Главница/сума на кредита.</param>
    /// <param name="annualRatePercent">Годишна лихва в проценти.</param>
    /// <param name="months">Срок в месеци.</param>
    /// <returns>Месечна анюитетна вноска.</returns>
    public decimal ComputeAnnuityPayment(decimal principal, decimal annualRatePercent, int months)
    {
        if (months <= 0) return 0m;
        
        double r = (double)(annualRatePercent / 100m / 12m);
        
        if (r == 0) return principal / months;
        
        double pow = Math.Pow(1 + r, months);

        double factor = r * pow / (pow - 1);

        return principal * (decimal)factor;
    }
}
