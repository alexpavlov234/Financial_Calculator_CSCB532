using System.Collections.Generic;

namespace Financial_Calculator_CSCB532.Classes;

/// <summary>
/// Клас, съдържащ всички нужни полета за имплементацията на калкулатора, както и гетъри и сетъри към тях
/// </summary>
public class CalculatorModel
{
    public decimal LoanAmount { get; set; }
    public int Period { get; set; }
    public decimal InterestRate { get; set; }
    public string PaymentType { get; set; } = "annu";
    
    public int DiscountPeriod { get; set; }
    public decimal DiscountInterest { get; set; }
    public int GratisPeriod { get; set; }
    
    public decimal ApplicationTax { get; set; } = 0m;
    public string ApplicationTaxType { get; set; } = "currency";
    public decimal ProcessingTax { get; set; } = 0m;
    public string ProcessingTaxType { get; set; } = "currency";
    public decimal OtherInitialTax { get; set; } = 0m;
    public string OtherInitialTaxType { get; set; } = "currency";
    
    public decimal YearlyManagementTax { get; set; } = 0m;
    public string YearlyManagementTaxType { get; set; } = "percent";  
    public decimal OtherYearlyTax { get; set; } = 0m;
    public string OtherYearlyTaxType { get; set; } = "percent";
    
    public decimal MonthlyManagementTax { get; set; } = 0m;
    public string MonthlyManagementTaxType { get; set; } = "currency";
    public decimal OtherMonthlyTax { get; set; } = 0m;
    public string OtherMonthlyTaxType { get; set; } = "currency";
}

/// <summary>
/// Клас с нужни полета за таблицата с информация, която искаме да се визуализира след натискане на бутона изчисли
/// </summary>
public class ScheduleRow
{
    public int Period { get; set; }
    public decimal TotalPayment { get; set; }
    public decimal Interest { get; set; }
    public decimal Principal { get; set; }
    public decimal Fees { get; set; }
    public decimal Balance { get; set; }
    public decimal CashFlow { get; set; } 
}

/// <summary>
/// Клас с полета, които ще се визуализират преди таблицата. Съдържа основна информация като месечна вноска, общо заплатена сума и ГПР-то
/// </summary>
public class CalculationResult
{
    public decimal MonthlyPayment { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal APR { get; set; }
    public List<ScheduleRow> Schedule { get; set; } = new();
}