using System;
using System.Collections.Generic;
using System.Linq;

namespace Financial_Calculator_CSCB532.Classes;
/// <summary>
/// Съдържа основната логика на калкулатора, включително изчисляване на такси, месечни вноски, лихви и ГПР
/// </summary>
public class CreditCalculatorEngineService
{
    // поле, което съдържа всички данни от класа CalculatorModel
    private readonly CalculatorModel _model;
    // данните, които потребителят е въвел в model се подават на _model, за да се работи с тях
    public CreditCalculatorEngineService(CalculatorModel model) => _model = model;
    
    /// <summary>
    /// Клас за анюитетните вноски
    /// </summary>
    /// <returns></returns>
    public CalculationResult CalculateFull()
{
    // създаваме празна променлива за резултата
    var result = new CalculationResult();
    // извикваме метод, който изчислява първоначалните такси
    decimal initialFees = CalculateInitialFees();
    // получаваме сумата, която банката дава на потребителя минус първоначалните такси
    decimal netLoanAmount = Math.Max(_model.LoanAmount - initialFees, 0m);
    // празен списък за данните
    var schedule = new List<ScheduleRow>();
    // започваме с първоначалната стойност на кредита
    decimal balance = _model.LoanAmount;
    // имаме опция за промоционална лихва за даден период. ако има такава, делим я на 100 и после на 12, за да получим сумата на промоционалната лихва за периода
    decimal promoRate = _model.DiscountInterest / 100m / 12m;
    // делим годишната лихва на 100 и на 12, за да получим стойността, която следва да се плаща всеки месец откъм лихва
    decimal normalRate = _model.InterestRate / 100m / 12m;
    // тук проверяваме дали има въведен промоционален период. ако да, използва се промо лихвата, ако не - използва се обикновената лихва
    // изчисляваме си каква ще е месечната вноска чрез подадената лихва
    decimal promoPMT = (_model.DiscountPeriod > 0) ? 
        PMT(_model.LoanAmount, promoRate, _model.Period) :  
        PMT(_model.LoanAmount, normalRate, _model.Period);
    
    decimal currentPMT = promoPMT;
    
    // в първия ред искаме да има таксите, кредита от банката и колко остава да заплати потребителя. останалото си остава непокътнато
    schedule.Add(new ScheduleRow { 
        Period = 0, TotalPayment = 0m, Interest = 0m, Principal = 0m, 
        Fees = initialFees, Balance = balance, CashFlow = netLoanAmount 
    });
    
    // цикъл с изчисления за всеки месец
    for (int i = 1; i <= _model.Period; i++)
    {
        bool recalculate = false;
        // проверяваме за въведени стойности за промо период или за гратисен период
        // нужно е, защото се променят сметките след края на тези периоди
        if (_model.DiscountPeriod > 0 && i == _model.DiscountPeriod + 1) recalculate = true;
        if (_model.GratisPeriod > 0 && i == _model.GratisPeriod + 1) recalculate = true;
        
        if (recalculate) {
            // при преизчисляване, търсим оставащите месеци за изплащане
            int remaining = _model.Period - i + 1;
            // изчисляваме отново месечната вноска 
            currentPMT = PMT(balance, normalRate, remaining); 
        }
        // проверка коя лихва следва да се използва
        decimal currentRate = (i <= _model.DiscountPeriod) ? promoRate : normalRate;
        // изчисляваме месечната лихвата
        decimal interest = Math.Round(balance * currentRate, 2);
        
        decimal monthlyFees = CalculateMonthlyFees(balance);
        decimal yearlyFee = 0m;
        // проверка за период по-голям от година и месец, който да е след изминала година
        if (i > 12 && i % 12 == 1) {
            // намираме годишните такси
            yearlyFee = GetFeeAmount(_model.YearlyManagementTax, _model.YearlyManagementTaxType, balance);
            yearlyFee += GetFeeAmount(_model.OtherYearlyTax, _model.OtherYearlyTaxType, balance);
        }
        decimal totalFees = Math.Round(monthlyFees + yearlyFee, 2);
        
        decimal principal;
        // главницата си остава нула, докато сме в гратисен период
        if (_model.GratisPeriod >= i) {
            principal = 0m;
        } else {
            // ако няма гратисен период, главницата става като извадим сумата за лихвата от месечната вноска. 
            principal = Math.Round(currentPMT - interest, 2);
            principal = Math.Max(principal, 0m);
        }
        decimal totalPayment = Math.Round(interest + principal, 2);
        decimal cashFlow = -(interest + principal + totalFees);
        decimal prevBalance = balance;
        balance -= principal;
        balance = Math.Round(Math.Max(balance, 0m), 2);
        
        // проверка дали на последния месец дължим повече от 0.01
        if (i == _model.Period && balance > 0.01m) {
            // ако да, прибавяме тази сума към последната главница
            principal += balance;
            // използваме новата главница за да изчислим наново сметките
            totalPayment = Math.Round(interest + principal, 2);
            cashFlow = -(interest + principal + totalFees);
            // дължимата сума става нула
            balance = 0m;
        }
        // добавяме нов ред с всички стойности
        schedule.Add(new ScheduleRow
        {
            Period = i, TotalPayment = totalPayment, Interest = interest, Principal = principal,
            Fees = totalFees, Balance = prevBalance, CashFlow = cashFlow
        });
    }
    // потребителят ще види таблицата, месечната вноска, общата платена сума (като пропуска първия ред, тъй като при него банката дава пари, а не получава) и гпр-то
    result.Schedule = schedule;
    result.MonthlyPayment = Math.Round(currentPMT, 2);
    result.TotalAmount = Math.Round(schedule.Skip(1).Sum(r => r.TotalPayment + r.Fees), 10);
    result.APR = CalculateAPR(schedule);
    return result;
}

    /// <summary>
    /// Клас за намаляващи вноски с подобна имплементацията на тази за анюитетните
    /// </summary>
    /// <returns></returns>
    public CalculationResult CalculateReducing()
    {
        var result = new CalculationResult();
        decimal initialFees = CalculateInitialFees();
        decimal netLoanAmount = Math.Max(_model.LoanAmount - initialFees, 0m);

        var schedule = new List<ScheduleRow>();
        decimal balance = _model.LoanAmount;

        decimal promoRate = _model.DiscountInterest / 100m / 12m;
        decimal normalRate = _model.InterestRate / 100m / 12m;
        // фиксирана месечна вноска, затова делим кредита на месеците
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
            // проверяваме дали имаме гратисен период и дали е свършил, за да изчислим наново главницата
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
                // ако сме извън гратисен период, проверяваме колко остава да се плати на банката. ако сумата е по-малка от главницата, тогава плащаме само нужното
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

    /// <summary>
    /// Намиране на начални такси и сумирането им
    /// </summary>
    private decimal CalculateInitialFees()
    {
        decimal fees = GetFeeAmount(_model.ApplicationTax, _model.ApplicationTaxType, _model.LoanAmount);
        fees += GetFeeAmount(_model.ProcessingTax, _model.ProcessingTaxType, _model.LoanAmount);
        fees += GetFeeAmount(_model.OtherInitialTax, _model.OtherInitialTaxType, _model.LoanAmount);
        // ако сумата на таксите е по-голяма от кредита, то тя става равна на кредита
        return Math.Round(Math.Min(fees, _model.LoanAmount), 2);
    }
    
    /// <summary>
    /// Намиране на месечни такси и сумирането им
    /// </summary>
    private decimal CalculateMonthlyFees(decimal balance)
    {
        decimal fees = GetFeeAmount(_model.MonthlyManagementTax, _model.MonthlyManagementTaxType, balance);
        fees += GetFeeAmount(_model.OtherMonthlyTax, _model.OtherMonthlyTaxType, balance);
        return Math.Round(fees, 2);
    }
    
    /// <summary>
    /// Намиране на такса спрямо нейния вид (процент, стойност)
    /// </summary>
    private decimal GetFeeAmount(decimal amount, string type, decimal baseAmount)
    {
        if (type == "percent") 
            return Math.Round(baseAmount * amount / 100m, 2);
        else
            return Math.Round(amount, 2);  
    }
    
    /// <summary>
    /// Намиране на месечната вноска чрез баланса, лихвата и периода
    /// </summary>
    private static decimal PMT(decimal pv, decimal rate, int nper)
    {
        // при липса на лихва, вноската е сумата от кредита делено на месеците
        if (rate == 0m) return pv / nper;
        decimal r = 1m + rate;
        decimal power = 1m;
        // тук умножаваме power по себе си толкова пъти, колкото месеци имаме (все едно лихвата на степен периода от месеци) 
        for (int i = 0; i < nper; i++)
        {
            power *= r;
            // ако полученото число е прекалено голямо, заменяме го с най-голямото възможно
            if (power > decimal.MaxValue / r) 
                // умножаваме кредита по лихвата и по максимално голямото число и после делим на максимално допустимото число минус единица
                return pv * rate * decimal.MaxValue / (decimal.MaxValue - 1m);
        }
        // ако полученото число не е прекалено голямо, директно използваме него и извършваме същото пресмятане
        return pv * rate * power / (power - 1m);
    }
    
    /// <summary>
    /// метод за намиране на ГПР, чрез ивикване на метода на Нютон
    /// </summary>
    private decimal CalculateAPR(List<ScheduleRow> schedule)
    {
        // създаваме нов паричен поток, като първата му стойност е даденото от банката (без извадени такси), а останалите стойности са плащанията към банката
        var cashflows = new List<decimal> { _model.LoanAmount };
        foreach (var row in schedule.Skip(1))
            cashflows.Add( -(row.TotalPayment + row.Fees) );
    
        decimal monthlyIRR = IRR(cashflows);
        // месечното гпр става годишно
        double monthlyIRRD = (double)monthlyIRR;
        double annualFactor = Math.Pow(1 + monthlyIRRD, 12);
        decimal annualAPR = ((decimal)annualFactor - 1m) * 100m;
    
        return Math.Round(annualAPR, 4);
    }
    
    /// <summary>
    /// Алгоритъмът Нютон-Рафсън. Започваме с предположение за някаква лихва. Можем да имаме най-много 100 итерации. Целим нетната настояща стойност да е по-малко от 0.0001
    /// </summary>
    private static decimal IRR(List<decimal> cashflows, decimal guess = 0.01m, int maxIter = 100, decimal tol = 0.000001m)
    {
        decimal rate = guess;
        for (int i = 0; i < maxIter; i++)
        {
            decimal npv = NPV(rate, cashflows);
            if (Math.Abs(npv) < tol) break;
            decimal npvDeriv = NPVDerivative(rate, cashflows);
            if (Math.Abs(npvDeriv) < tol) break;
            // доближаваме се максимално до правилната лихва
            rate -= npv / npvDeriv;
            // гаранция, че няма да получим негативна лихва
            if (rate < -0.99m) rate = guess;
        }
        return rate;
    }
    
    /// <summary>
    /// метод за изчисляване на нпв, целящ 0 като резултат като максимална разлика между дадена и получена сума от банката
    /// </summary>
    private static decimal NPV(decimal rate, List<decimal> cashflows)
    {
        decimal npv = 0m;
        // обхождане на всеки месец
        for (int t = 0; t < cashflows.Count; t++)
            // първо добавяме сумата от банката и после вадим различни стойности според изчисленията, като целим npv да стане 0 (или свършат месеците). 
            npv += cashflows[t] / (decimal)Math.Pow(1 + (double)rate, t);
        return npv;
    }

    /// <summary>
    /// метод, използващ производна, за по-бързо изчисляване на нпв стойността и нейната точност
    /// </summary>
    private static decimal NPVDerivative(decimal rate, List<decimal> cashflows)
    {
        decimal deriv = 0m;
        for (int t = 1; t < cashflows.Count; t++)
            deriv -= cashflows[t] * t / (decimal)Math.Pow(1 + (double)rate, t + 1);
        return deriv;
    }
}