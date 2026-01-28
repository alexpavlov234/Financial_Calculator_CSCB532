using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Financial_Calculator_CSCB532.Classes;

namespace Financial_Calculator_CSCB532_Test;

public class LeasingCalculatorServiceTests
{
    #region CalculateTaxes Tests

    [Fact]
    public void CalculateTaxes_WithZeroFee_ReturnsZero()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 10000,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        decimal result = service.CalculateTaxes(model);

        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateTaxes_WithFeeInLeva_ReturnsExactFeeAmount()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 10000,
            InitialProcessingFee = 500,
            InitialProcessingFeeUnit = Unit.Leva
        };

        decimal result = service.CalculateTaxes(model);

        Assert.Equal(500, result);
    }

    [Fact]
    public void CalculateTaxes_WithFeeInPercent_ReturnsCalculatedPercentage()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 10000,
            InitialProcessingFee = 5,
            InitialProcessingFeeUnit = Unit.Percent
        };

        decimal result = service.CalculateTaxes(model);

        Assert.Equal(500, result);
    }

    [Fact]
    public void CalculateTaxes_WithNegativeFee_ReturnsZero()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 10000,
            InitialProcessingFee = -100,
            InitialProcessingFeeUnit = Unit.Leva
        };

        decimal result = service.CalculateTaxes(model);

        Assert.Equal(0, result);
    }

    #endregion

    #region CalculateTotalPaidWithTaxes Tests

    [Fact]
    public void CalculateTotalPaidWithTaxes_WithValidInput_ReturnsCorrectTotal()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            MonthlyPayment = 100,
            LeasingPeriodInMonths = 12,
            InitialPayment = 500
        };
        decimal taxes = 200;

        decimal result = service.CalculateTotalPaidWithTaxes(model, taxes);

        Assert.Equal(1900, result);
    }

    [Fact]
    public void CalculateTotalPaidWithTaxes_WithZeroMonthlyPayment_ReturnsInitialPaymentPlusTaxes()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            MonthlyPayment = 0,
            LeasingPeriodInMonths = 12,
            InitialPayment = 1000
        };
        decimal taxes = 100;

        decimal result = service.CalculateTotalPaidWithTaxes(model, taxes);

        Assert.Equal(1100, result);
    }

    [Fact]
    public void CalculateTotalPaidWithTaxes_WithZeroTaxes_ReturnsPaymentsOnly()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            MonthlyPayment = 200,
            LeasingPeriodInMonths = 6,
            InitialPayment = 300
        };
        decimal taxes = 0;

        decimal result = service.CalculateTotalPaidWithTaxes(model, taxes);

        Assert.Equal(1500, result);
    }

    #endregion

    #region CalculateRepayments Tests

    [Fact]
    public void CalculateRepayments_WithZeroApr_ReturnsSumOfAllPayments()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            MonthlyPayment = 100,
            LeasingPeriodInMonths = 12,
            InitialPayment = 500
        };
        decimal apr = 0;
        decimal taxes = 200;

        decimal result = service.CalculateRepayments(model, apr, taxes);

        Assert.Equal(1900, result);
    }

    [Fact]
    public void CalculateRepayments_WithPositiveApr_ReturnsDiscountedValue()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            MonthlyPayment = 100,
            LeasingPeriodInMonths = 12,
            InitialPayment = 500
        };
        decimal apr = 0.1m;
        decimal taxes = 0;

        decimal result = service.CalculateRepayments(model, apr, taxes);

        decimal undiscountedSum = taxes + model.InitialPayment + (model.MonthlyPayment * model.LeasingPeriodInMonths);
        Assert.True(result < undiscountedSum);
    }

    #endregion

    #region Calculate (Full Calculation) Tests

    [Fact]
    public void Calculate_WithValidInput_ReturnsNonNullResult()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 10000,
            InitialPayment = 2000,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 700,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var result = service.Calculate(model);

        Assert.NotNull(result);
    }

    [Fact]
    public void Calculate_WhenPaymentsEqualPrice_ReturnsNearZeroApr()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 1200,
            InitialPayment = 200,
            LeasingPeriodInMonths = 10,
            MonthlyPayment = 100,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var result = service.Calculate(model);

        Assert.InRange(result.Apr, 0m, 0.01m);
    }

    [Fact]
    public void Calculate_WithProcessingFeeInLeva_IncludesTaxesInTotal()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 10000,
            InitialPayment = 2000,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 700,
            InitialProcessingFee = 500,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var result = service.Calculate(model);

        Assert.Equal(500, result.Taxes);
        Assert.Equal(10900, result.TotalPaidWithTaxes);
    }

    [Fact]
    public void Calculate_WithProcessingFeeInPercent_CalculatesTaxesCorrectly()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 20000,
            InitialPayment = 5000,
            LeasingPeriodInMonths = 24,
            MonthlyPayment = 650,
            InitialProcessingFee = 2,
            InitialProcessingFeeUnit = Unit.Percent
        };

        var result = service.Calculate(model);

        Assert.Equal(400, result.Taxes);
    }

    [Fact]
    public void Calculate_WithNoFees_ReturnsZeroTaxes()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 15000,
            InitialPayment = 3000,
            LeasingPeriodInMonths = 18,
            MonthlyPayment = 750,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var result = service.Calculate(model);

        Assert.Equal(0, result.Taxes);
    }

    [Fact]
    public void Calculate_TotalPaidWithTaxes_EqualsExpectedFormula()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 12000,
            InitialPayment = 2400,
            LeasingPeriodInMonths = 24,
            MonthlyPayment = 420,
            InitialProcessingFee = 3,
            InitialProcessingFeeUnit = Unit.Percent
        };

        var result = service.Calculate(model);

        decimal expectedTaxes = 360;
        decimal expectedTotal = 420 * 24 + 2400 + 360;

        Assert.Equal(expectedTaxes, result.Taxes);
        Assert.Equal(expectedTotal, result.TotalPaidWithTaxes);
    }

    #endregion

    #region LeasingInputModel Validation Tests

    [Fact]
    public void LeasingInputModel_DefaultValues_AreCorrect()
    {
        var model = new LeasingInputModel();

        Assert.Equal(0, model.InitialProcessingFee);
        Assert.Equal(Unit.Leva, model.InitialProcessingFeeUnit);
    }

    [Fact]
    public void LeasingInputModel_CanSetAllProperties()
    {
        var model = new LeasingInputModel();

        model.StockPriceWithVat = 50000;
        model.InitialPayment = 10000;
        model.LeasingPeriodInMonths = 36;
        model.MonthlyPayment = 900;
        model.InitialProcessingFee = 5;
        model.InitialProcessingFeeUnit = Unit.Percent;

        Assert.Equal(50000, model.StockPriceWithVat);
        Assert.Equal(10000, model.InitialPayment);
        Assert.Equal(36, model.LeasingPeriodInMonths);
        Assert.Equal(900, model.MonthlyPayment);
        Assert.Equal(5, model.InitialProcessingFee);
        Assert.Equal(Unit.Percent, model.InitialProcessingFeeUnit);
    }

    [Fact]
    public void LeasingInputModel_Validation_PassesForMinimumValues()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = LeasingInputModel.StockPriceMin,
            InitialPayment = LeasingInputModel.InitialPaymentMin,
            LeasingPeriodInMonths = LeasingInputModel.LeasingPeriodMin,
            MonthlyPayment = 1,
            InitialProcessingFee = LeasingInputModel.ProcessingFeeMin
        };

        var results = ValidateModel(model);

        Assert.Empty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsWhenMonthlyPaymentIsZeroWithLeasingPeriod()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 1000,
            InitialPayment = 100,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 0,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsWhenInitialPaymentExceedsStockPrice()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 1000,
            InitialPayment = 1500,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 100,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsWhenProcessingFeePercentIsAbove100()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 1000,
            InitialPayment = 100,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 100,
            InitialProcessingFee = 101,
            InitialProcessingFeeUnit = Unit.Percent
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsWhenProcessingFeeInLevaExceedsStockPrice()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 1000,
            InitialPayment = 100,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 100,
            InitialProcessingFee = 1500,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsWhenFinancedAmountIsZeroOrLess()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 1000,
            InitialPayment = 1000,
            LeasingPeriodInMonths = 12,
            MonthlyPayment = 100,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsBelowMinimums()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = LeasingInputModel.StockPriceMin - 1,
            InitialPayment = LeasingInputModel.InitialPaymentMin - 1,
            LeasingPeriodInMonths = LeasingInputModel.LeasingPeriodMin - 1,
            MonthlyPayment = LeasingInputModel.MonthlyPaymentMin - 1,
            InitialProcessingFee = LeasingInputModel.ProcessingFeeMin - 1
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    [Fact]
    public void LeasingInputModel_Validation_FailsAboveMaximums()
    {
        var model = new LeasingInputModel
        {
            StockPriceWithVat = LeasingInputModel.StockPriceMax + 1,
            InitialPayment = LeasingInputModel.InitialPaymentMax + 1,
            LeasingPeriodInMonths = LeasingInputModel.LeasingPeriodMax + 1,
            MonthlyPayment = LeasingInputModel.MonthlyPaymentMax + 1,
            InitialProcessingFee = LeasingInputModel.ProcessingFeeMax + 1
        };

        var results = ValidateModel(model);

        Assert.NotEmpty(results);
    }

    #endregion

    #region Edge Cases Tests

    [Fact]
    public void Calculate_WithMinimumValidValues_DoesNotThrow()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 100,
            InitialPayment = 0,
            LeasingPeriodInMonths = 1,
            MonthlyPayment = 0,
            InitialProcessingFee = 0,
            InitialProcessingFeeUnit = Unit.Leva
        };

        var exception = Record.Exception(() => service.Calculate(model));

        Assert.Null(exception);
    }

    [Fact]
    public void Calculate_WithLargeValues_HandlesCorrectly()
    {
        var service = new LeasingCalculatorService();
        var model = new LeasingInputModel
        {
            StockPriceWithVat = 500000,
            InitialPayment = 300000,
            LeasingPeriodInMonths = 240,
            MonthlyPayment = 900,
            InitialProcessingFee = 1,
            InitialProcessingFeeUnit = Unit.Percent
        };

        var result = service.Calculate(model);

        Assert.True(result.Apr > 0);
        Assert.True(result.TotalPaidWithTaxes > 0);
        Assert.Equal(5000, result.Taxes);
    }

    #endregion

    #region Unit Enum Tests

    [Fact]
    public void Unit_LevaValue_IsZero()
    {
        Assert.Equal(0, (int)Unit.Leva);
    }

    [Fact]
    public void Unit_PercentValue_IsOne()
    {
        Assert.Equal(1, (int)Unit.Percent);
    }

    #endregion

    private static IList<ValidationResult> ValidateModel(LeasingInputModel model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, true);
        return results;
    }
}
