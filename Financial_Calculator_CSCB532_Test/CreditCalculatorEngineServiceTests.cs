using Financial_Calculator_CSCB532.Classes;

namespace Financial_Calculator_CSCB532_Test;

public class CreditCalculatorEngineServiceTests
{
    [Fact]
    public void CalculateFull_BasicAnnuity_ReturnsCorrectMonthlyPayment()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            PaymentType = "annu"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.NotNull(result);
        Assert.Equal(13, result.Schedule.Count);
        Assert.True(result.MonthlyPayment > 88m && result.MonthlyPayment < 90m);
    }

    [Fact]
    public void CalculateFull_ZeroInterest_PaymentIsSimpleDivision()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1200m, 
            Period = 12, 
            InterestRate = 0m 
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(100m, result.MonthlyPayment);
    }
// ?
    [Fact]
    public void CalculateReducing_FixedPrincipal_EachMonthPrincipalSame()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1200m, 
            Period = 12, 
            InterestRate = 0m,
            PaymentType = "redu"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateReducing();

        var principals = result.Schedule.Skip(1).Select(r => r.Principal).Distinct().ToList();
        Assert.Single(principals);
        Assert.Equal(100m, principals[0]);
    }

    [Fact]
    public void CalculateReducing_WithInterest_PaymentDecreases()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1200m, 
            Period = 12, 
            InterestRate = 12m,
            PaymentType = "redu"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateReducing();

        var firstPayment = result.Schedule[1].TotalPayment;
        var lastPayment = result.Schedule[12].TotalPayment;
        
        Assert.True(firstPayment > lastPayment);

    }

    [Fact]
    public void CalculateFull_InitialFees_PercentType_CalculatesCorrectly()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            ApplicationTax = 1m,
            ApplicationTaxType = "percent"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(10m, result.Schedule[0].Fees);
    }

    [Fact]
    public void CalculateFull_InitialFees_CurrencyType_CalculatesCorrectly()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            ApplicationTax = 50m,
            ApplicationTaxType = "currency"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(50m, result.Schedule[0].Fees);
    }

    [Fact]
    public void CalculateFull_MultipleInitialFees_SumsTogether()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            ApplicationTax = 1m,
            ApplicationTaxType = "percent",
            ProcessingTax = 20m,
            ProcessingTaxType = "currency",
            OtherInitialTax = 0.5m,
            OtherInitialTaxType = "percent"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(35m, result.Schedule[0].Fees);
    }

    [Fact]
    public void CalculateFull_MonthlyFees_AppliedEachMonth()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 3, 
            InterestRate = 12m,
            MonthlyManagementTax = 5m,
            MonthlyManagementTaxType = "currency"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        for (int i = 1; i <= 3; i++)
        {
            Assert.Equal(5m, result.Schedule[i].Fees);
        }
    }

    [Fact]
    public void CalculateFull_GratisPeriod_PrincipalZeroFirstMonths()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            GratisPeriod = 3
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(0m, result.Schedule[1].Principal);
        Assert.Equal(0m, result.Schedule[2].Principal);
        Assert.Equal(0m, result.Schedule[3].Principal);
        Assert.True(result.Schedule[4].Principal > 0m);
    }

    [Fact]
    public void CalculateFull_GratisPeriodFullTerm_OnlyInterestPaid()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            GratisPeriod = 12
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        for (int i = 1; i <= 11; i++)
        {
            Assert.Equal(0m, result.Schedule[i].Principal);
        }
        Assert.True(result.Schedule[12].Principal > 0m);
    }

    [Fact]
    public void CalculateFull_DiscountPeriod_LowerRateFirstMonths()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            DiscountPeriod = 3,
            DiscountInterest = 6m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        var promoInterest = result.Schedule[1].Interest;
        var normalInterest = result.Schedule[4].Interest;
        
        Assert.True(promoInterest < normalInterest);
    }

    [Fact]
    public void CalculateFull_DiscountThenNormal_PMTRecalculates()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            DiscountPeriod = 3,
            DiscountInterest = 9m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        var paymentMonth3 = result.Schedule[3].TotalPayment;
        var paymentMonth4 = result.Schedule[4].TotalPayment;
        
        Assert.NotEqual(paymentMonth3, paymentMonth4);
    }

    [Fact]
    public void CalculateFull_WithFees_APRGreaterThanNominalRate()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m,
            ApplicationTax = 1m,
            ApplicationTaxType = "percent"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.True(result.APR > 12m && result.APR < 13m);
    }

    [Fact]
    public void CalculateFull_LargeAmount_HandlesCorrectly()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000000m, 
            Period = 360, 
            InterestRate = 4.5m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.True(result.MonthlyPayment > 0m);
        Assert.Equal(361, result.Schedule.Count);
    }

    [Fact]
    public void CalculateFull_HighInterestRate_StillCalculates()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 50m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.True(result.MonthlyPayment > 0m);
        Assert.True(result.TotalAmount > model.LoanAmount);
        Assert.True(result.APR > 63m && result.APR < 64m);
    }

    [Fact]
    public void CalculateFull_ScheduleBalanceDecreases()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 10000m, 
            Period = 24, 
            InterestRate = 8m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        for (int i = 0; i < result.Schedule.Count - 1; i++)
        {
            Assert.True(result.Schedule[i].Balance >= result.Schedule[i + 1].Balance);
        }
    }

    [Fact]
    public void CalculateFull_CashFlowConsistency()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1000m, 
            Period = 12, 
            InterestRate = 12m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(1000m, result.Schedule[0].CashFlow);
        for (int i = 1; i < result.Schedule.Count; i++)
        {
            Assert.True(result.Schedule[i].CashFlow < 0m);
        }
    }
    
    [Fact]
    public void CalculateFull_YearlyFees_AppliedAfter12Months()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 10000m, 
            Period = 25, 
            InterestRate = 6m,
            YearlyManagementTax = 50m,
            YearlyManagementTaxType = "currency",
            OtherYearlyTax = 0.5m,
            OtherYearlyTaxType = "percent"
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        for (int i = 1; i <= 12; i++)
        {
            Assert.Equal(0m, result.Schedule[i].Fees);
        }
        
        Assert.True(result.Schedule[13].Fees > 76m && result.Schedule[13].Fees < 77m);
        Assert.True(result.Schedule[25].Fees > 51m && result.Schedule[25].Fees < 53m);
    }

    [Fact]
    public void CalculateFull_GratisAndDiscountPeriods_BothAppliedCorrectly()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 5000m, 
            Period = 12, 
            InterestRate = 12m,
            GratisPeriod = 2,
            DiscountPeriod = 5,
            DiscountInterest = 3m
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateFull();

        Assert.Equal(0m, result.Schedule[1].Principal);
        Assert.Equal(0m, result.Schedule[2].Principal);
        Assert.True(result.Schedule[3].Principal > 0m);
        
        var discountInterest = result.Schedule[3].Interest;
        var normalInterest = result.Schedule[6].Interest;
        
        Assert.True(normalInterest > discountInterest);
        Assert.NotEqual(result.Schedule[3].TotalPayment, result.Schedule[6].TotalPayment);
    }

    [Fact]
    public void CalculateReducing_GratisPeriod_RecalculatesFixedPrincipal()
    {
        var model = new CalculatorModel 
        { 
            LoanAmount = 1200m, 
            Period = 12, 
            InterestRate = 6m,
            PaymentType = "redu",
            GratisPeriod = 3
        };
        var engine = new CreditCalculatorEngineService(model);

        var result = engine.CalculateReducing();

        Assert.Equal(0m, result.Schedule[1].Principal);
        Assert.Equal(0m, result.Schedule[2].Principal);
        Assert.Equal(0m, result.Schedule[3].Principal);
        Assert.Equal(1200m, result.Schedule[3].Balance);
        
        var fixedPrincipal = result.Schedule[4].Principal;
        Assert.True(fixedPrincipal > 100m);
        Assert.True(fixedPrincipal < 140m);
        
        for (int i = 4; i <= 11; i++)
        {
            Assert.Equal(fixedPrincipal, result.Schedule[i].Principal, 2);
        }
        
        Assert.Equal(133.36m, result.Schedule[12].Balance);
    }

}