using System;
using System.Collections.Generic;
using System.Linq;

namespace Financial_Calculator_CSCB532.Classes;

public class CreditCalculatorEngine
{
    private readonly CalculatorModel _model;
    public CreditCalculatorEngine(CalculatorModel model) => _model = model;

    public CalculationResult CalculateFull()
{
    var result = new CalculationResult();
    decimal initialFees = CalculateInitialFees();
    decimal netLoanAmount = Math.Max(_model.LoanAmount - initialFees, 0m);
    
    var schedule = new List<ScheduleRow>();
    decimal balance = _model.LoanAmount;
    decimal promoRate = _model.DiscountInterest / 100m / 12m;
    decimal normalRate = _model.InterestRate / 100m / 12m;
    decimal promoPMT = (_model.DiscountPeriod > 0) ? 
        PMT(_model.LoanAmount, promoRate, _model.Period) :  
        PMT(_model.LoanAmount, normalRate, _model.Period);
    
    decimal currentPMT = promoPMT;
    
    schedule.Add(new ScheduleRow { 
        Period = 0, TotalPayment = 0m, Interest = 0m, Principal = 0m, 
        Fees = initialFees, Balance = balance, CashFlow = netLoanAmount 
    });
    
    for (int i = 1; i <= _model.Period; i++)
    {
        bool recalculate = false;
        if (_model.DiscountPeriod > 0 && i == _model.DiscountPeriod + 1) recalculate = true;
        if (_model.GratisPeriod > 0 && i == _model.GratisPeriod + 1) recalculate = true;
        
        if (recalculate) {
            int remaining = _model.Period - i + 1;
            currentPMT = PMT(balance, normalRate, remaining); 
        }
        decimal currentRate = (i <= _model.DiscountPeriod) ? promoRate : normalRate;
        decimal interest = Math.Round(balance * currentRate, 2);
        
        decimal monthlyFees = CalculateMonthlyFees(balance);
        decimal yearlyFee = 0m;
        if (i > 12 && i % 12 == 1) {
            yearlyFee = GetFeeAmount(_model.YearlyManagementTax, _model.YearlyManagementTaxType, balance);
            yearlyFee += GetFeeAmount(_model.OtherYearlyTax, _model.OtherYearlyTaxType, balance);
        }
        decimal totalFees = Math.Round(monthlyFees + yearlyFee, 2);
        
        decimal principal;
        if (_model.GratisPeriod >= i) {
            principal = 0m;
        } else {
            principal = Math.Round(currentPMT - interest, 2);
            principal = Math.Max(principal, 0m);
        }
        decimal totalPayment = Math.Round(interest + principal, 2);
        decimal cashFlow = -(interest + principal + totalFees);
        decimal prevBalance = balance;
        balance -= principal;
        balance = Math.Round(Math.Max(balance, 0m), 2);
        
        if (i == _model.Period && balance > 0.01m) {
            principal += balance;
            totalPayment = Math.Round(interest + principal, 2);
            cashFlow = -(interest + principal + totalFees);
            balance = 0m;
        }
        
        schedule.Add(new ScheduleRow
        {
            Period = i, TotalPayment = totalPayment, Interest = interest, Principal = principal,
            Fees = totalFees, Balance = prevBalance, CashFlow = cashFlow
        });
    }
    result.Schedule = schedule;
    result.MonthlyPayment = Math.Round(currentPMT, 2);
    result.TotalAmount = Math.Round(schedule.Skip(1).Sum(r => r.TotalPayment + r.Fees), 10);
    result.APR = CalculateAPR(schedule);
    return result;
}

public CalculationResult CalculateReducing()
{
    var result = new CalculationResult();
    decimal initialFees = CalculateInitialFees();
    decimal netLoanAmount = Math.Max(_model.LoanAmount - initialFees, 0m);

    var schedule = new List<ScheduleRow>();
    decimal balance = _model.LoanAmount;

    decimal promoRate = _model.DiscountInterest / 100m / 12m;
    decimal normalRate = _model.InterestRate / 100m / 12m;
    decimal fixedPrincipal = Math.Round(_model.LoanAmount / _model.Period, 2);

    schedule.Add(new ScheduleRow
    {
        Period = 0,
        TotalPayment = 0m,
        Interest = 0m,
        Principal = 0m,
        Fees = initialFees,
        Balance = balance,
        CashFlow = netLoanAmount
    });

    for (int i = 1; i <= _model.Period; i++)
    {
        if (i == _model.GratisPeriod + 1 && _model.GratisPeriod > 0)
        {
            int remaining = _model.Period - i + 1;  
            fixedPrincipal = Math.Round(balance / remaining, 2);  
        }

        decimal currentRate = (i <= _model.DiscountPeriod && _model.DiscountPeriod > 0)
            ? promoRate
            : normalRate;

        decimal interest = Math.Round(balance * currentRate, 2);

        decimal monthlyFees = CalculateMonthlyFees(balance);
        decimal yearlyFee = 0m;
        if (i > 12 && i % 12 == 1)
        {
            yearlyFee = GetFeeAmount(_model.YearlyManagementTax, _model.YearlyManagementTaxType, balance);
            yearlyFee += GetFeeAmount(_model.OtherYearlyTax, _model.OtherYearlyTaxType, balance);
        }
        decimal totalFees = Math.Round(monthlyFees + yearlyFee, 2);

        decimal principal;

        if (_model.GratisPeriod >= i)
        {
            principal = 0m;
        }
        else
        {
            principal = Math.Min(fixedPrincipal, balance);
        }

        decimal totalPayment = Math.Round(interest + principal, 2);

        decimal cashFlow = -(interest + principal + totalFees);

        decimal prevBalance = balance;
        balance -= principal;
        balance = Math.Round(Math.Max(balance, 0m), 2);

        if (i == _model.Period && balance > 0.01m)
        {
            principal += balance;
            totalPayment = Math.Round(interest + principal, 2);
            cashFlow = -(interest + principal + totalFees);
            balance = 0m;
        }

        schedule.Add(new ScheduleRow
        {
            Period = i,
            TotalPayment = totalPayment,
            Interest = interest,
            Principal = principal,
            Fees = totalFees,
            Balance = prevBalance,
            CashFlow = cashFlow
        });
    }

    result.Schedule = schedule;
    result.MonthlyPayment = Math.Round(schedule.First(r => r.Period == 1).TotalPayment, 10);
    result.TotalAmount = Math.Round(schedule.Skip(1).Sum(r => r.TotalPayment + r.Fees), 10);
    result.APR = CalculateAPR(schedule);

    return result;
}

    private decimal CalculateInitialFees()
    {
        decimal fees = GetFeeAmount(_model.ApplicationTax, _model.ApplicationTaxType, _model.LoanAmount);
        fees += GetFeeAmount(_model.ProcessingTax, _model.ProcessingTaxType, _model.LoanAmount);
        fees += GetFeeAmount(_model.OtherInitialTax, _model.OtherInitialTaxType, _model.LoanAmount);
        return Math.Round(Math.Min(fees, _model.LoanAmount), 2);
    }

    private decimal CalculateMonthlyFees(decimal balance)
    {
        decimal fees = GetFeeAmount(_model.MonthlyManagementTax, _model.MonthlyManagementTaxType, balance);
        fees += GetFeeAmount(_model.OtherMonthlyTax, _model.OtherMonthlyTaxType, balance);
        return Math.Round(fees, 2);
    }
    
    private decimal GetFeeAmount(decimal amount, string type, decimal baseAmount)
    {
        if (type == "percent") 
            return Math.Round(baseAmount * amount / 100m, 2);
        else
            return Math.Round(amount, 2);  
    }
    
    private static decimal PMT(decimal pv, decimal rate, int nper)
    {
        if (rate == 0m) return pv / nper;
        decimal r = 1m + rate;
        decimal power = 1m;
        
        for (int i = 0; i < nper; i++)
        {
            power *= r;
            if (power > decimal.MaxValue / r) 
                return pv * rate * decimal.MaxValue / (decimal.MaxValue - 1m);
        }
        return pv * rate * power / (power - 1m);
    }
    
    private decimal CalculateAPR(List<ScheduleRow> schedule)
    {
        var cashflows = new List<decimal> { _model.LoanAmount };
        foreach (var row in schedule.Skip(1))
            cashflows.Add( -(row.TotalPayment + row.Fees) );
    
        decimal monthlyIRR = IRR(cashflows);
        
        double monthlyIRRD = (double)monthlyIRR;
        double annualFactor = Math.Pow(1 + monthlyIRRD, 12);
        decimal annualAPR = ((decimal)annualFactor - 1m) * 100m;
    
        return Math.Round(annualAPR, 4);
    }

    private static decimal IRR(List<decimal> cashflows, decimal guess = 0.01m, int maxIter = 100, decimal tol = 0.000001m)
    {
        decimal rate = guess;
        for (int i = 0; i < maxIter; i++)
        {
            decimal npv = NPV(rate, cashflows);
            if (Math.Abs(npv) < tol) break;
            decimal npvDeriv = NPVDerivative(rate, cashflows);
            if (Math.Abs(npvDeriv) < tol) break;
            rate -= npv / npvDeriv;
            if (rate < -0.99m) rate = guess;
        }
        return rate;
    }

    private static decimal NPV(decimal rate, List<decimal> cashflows)
    {
        decimal npv = 0m;
        for (int t = 0; t < cashflows.Count; t++)
            npv += cashflows[t] / (decimal)Math.Pow(1 + (double)rate, t);
        return npv;
    }

    private static decimal NPVDerivative(decimal rate, List<decimal> cashflows)
    {
        decimal deriv = 0m;
        for (int t = 1; t < cashflows.Count; t++)
            deriv -= cashflows[t] * t / (decimal)Math.Pow(1 + (double)rate, t + 1);
        return deriv;
    }
}