using Financial_Calculator_CSCB532.Classes;

namespace Financtial_Calculator_CSCB532_Test;

public class RefinanceCalculatorServiceTests
{
    [Fact]
    public void ComputeAnnuityPayment_WhenAnnualRateIsZero_ReturnsPrincipalDividedByMonths()
    {
        
        var svc = new RefinanceCalculatorService();
        decimal principal = 12000m;
        decimal annualRatePercent = 0m;
        int months = 12;

        
        var payment = svc.ComputeAnnuityPayment(principal, annualRatePercent, months);

        
        Assert.Equal(1000m, payment);
    }

    [Fact]
    public void ComputeAnnuityPayment_WithTypicalValues_IsCloseToExpected()
    {
        
        var svc = new RefinanceCalculatorService();
        decimal principal = 250000m;
        decimal annualRatePercent = 6.25m;
        int months = 360;

        
        var payment = svc.ComputeAnnuityPayment(principal, annualRatePercent, months);

        
        Assert.InRange(payment, 1539.20m, 1539.40m);
    }

    [Fact]
    public void Calculate_WithSampleInput_ReturnsExpectedKeyOutputs()
    {
        
        var svc = new RefinanceCalculatorService();

        var input = new RefinanceInputModel
        {
            CurrentLoanAmount = 250000m,
            CurrentInterestRatePercent = 6.25m,
            CurrentTermMonths = 360,
            OriginationYear = 2020,

            NewLoanAmount = 195000m,
            NewInterestRatePercent = 5m,
            NewTermMonths = 360,

            RefinanceFees = 3500m
        };

        int currentYear = 2025; 

        
        var result = svc.Calculate(input, currentYear);

        
        Assert.InRange(result.OldPayment, 1539.20m, 1539.40m);
        Assert.InRange(result.NewPayment, 1046.70m, 1046.90m);

        Assert.InRange(result.MonthlySavings, 492.40m, 492.60m);

        Assert.Equal(60, result.ElapsedMonths);
        Assert.Equal(300, result.RemainingMonths);

        Assert.Equal(8, result.BreakEvenMonths);

        
        Assert.InRange(result.LifetimeSavings, 144200m, 144300m);
    }

    [Fact]
    public void Calculate_WhenSavingsIsNotPositive_BreakEvenIsZero()
    {
        
        var svc = new RefinanceCalculatorService();

        var input = new RefinanceInputModel
        {
            CurrentLoanAmount = 100000m,
            CurrentInterestRatePercent = 3m,
            CurrentTermMonths = 120,
            OriginationYear = 2020,

            NewLoanAmount = 100000m,
            NewInterestRatePercent = 10m,
            NewTermMonths = 120,

            RefinanceFees = 2000m
        };

        int currentYear = 2025;

        var result = svc.Calculate(input, currentYear);

        Assert.True(result.MonthlySavings <= 0m);
        Assert.Equal(0, result.BreakEvenMonths);
    }

    [Fact]
    public void Calculate_WhenOriginationYearIsInFuture_ElapsedMonthsClampedToZero()
    {
        var svc = new RefinanceCalculatorService();

        var input = new RefinanceInputModel
        {
            CurrentLoanAmount = 100000m,
            CurrentInterestRatePercent = 5m,
            CurrentTermMonths = 120,
            OriginationYear = 2030, 

            NewLoanAmount = 90000m,
            NewInterestRatePercent = 4m,
            NewTermMonths = 120,

            RefinanceFees = 1000m
        };

        int currentYear = 2025;

        var result = svc.Calculate(input, currentYear);

        Assert.Equal(0, result.ElapsedMonths);
        Assert.Equal(120, result.RemainingMonths);
    }
}
