using System.ComponentModel.DataAnnotations;

namespace Financial_Calculator_CSCB532.Classes;

public sealed class RefinanceInputModel
{
    [Range(0.01, double.MaxValue, ErrorMessage = "Моля въведете сума на текущия кредит!")]
    public decimal? CurrentLoanAmount { get; set; }

    [Range(0.0, 100.0, ErrorMessage = "Моля въведете лихва по текущия кредит (0% - 100%)!")]
    public decimal? CurrentInterestRatePercent { get; set; }

    [Range(1, 2000, ErrorMessage = "Моля въведете срок на текущия кредит (в месеци)!")]
    public int? CurrentTermMonths { get; set; }

    [Range(1900, 3000, ErrorMessage = "Моля въведете валидна година на отпускане!")]
    public int? OriginationYear { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Моля въведете сума на новия кредит!")]
    public decimal? NewLoanAmount { get; set; }

    [Range(0.0, 100.0, ErrorMessage = "Моля въведете нова лихва (0% - 100%)!")]
    public decimal? NewInterestRatePercent { get; set; }

    [Range(1, 2000, ErrorMessage = "Моля въведете нов срок (в месеци)!")]
    public int? NewTermMonths { get; set; }

    [Range(0.0, double.MaxValue, ErrorMessage = "Моля въведете такси за рефинансиране (>= 0)!")]
    public decimal? RefinanceFees { get; set; }
}