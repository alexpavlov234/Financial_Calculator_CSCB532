using System.ComponentModel.DataAnnotations;

namespace Financial_Calculator_CSCB532.Classes;

/// <summary>
/// Входен модел за калкулатора за рефинансиране на кредит.
/// Съдържа данните за текущия кредит, новия кредит и еднократните такси.
/// Използва се от Blazor EditForm и се валидира чрез DataAnnotations.
/// </summary>
public sealed class RefinanceInputModel
{
    /// <summary>
    /// Сума на текущия кредит (главница/остатък), върху която се изчислява месечната вноска.
    /// </summary>
    [Range(0.01, double.MaxValue, ErrorMessage = "Моля въведете сума на текущия кредит!")]
    public decimal? CurrentLoanAmount { get; set; }

    /// <summary>
    /// Годишна лихва на текущия кредит в проценти (например 6.25 означава 6.25%).
    /// </summary>
    [Range(0.0, 100.0, ErrorMessage = "Моля въведете лихва по текущия кредит (0% - 100%)!")]
    public decimal? CurrentInterestRatePercent { get; set; }

    /// <summary>
    /// Общ срок на текущия кредит в месеци (например 360 за 30 години).
    /// </summary>
    [Range(1, 2000, ErrorMessage = "Моля въведете срок на текущия кредит (в месеци)!")]
    public int? CurrentTermMonths { get; set; }

    /// <summary>
    /// Година на отпускане на текущия кредит.
    /// Използва се за изчисляване на изминалите месеци
    /// </summary>
    [Range(1900, 3000, ErrorMessage = "Моля въведете валидна година на отпускане!")]
    public int? OriginationYear { get; set; }

    /// <summary>
    /// Сума на новия кредит след рефинансиране.
    /// </summary>
    [Range(0.01, double.MaxValue, ErrorMessage = "Моля въведете сума на новия кредит!")]
    public decimal? NewLoanAmount { get; set; }

    /// <summary>
    /// Годишна лихва на новия кредит в проценти.
    /// </summary>
    [Range(0.0, 100.0, ErrorMessage = "Моля въведете нова лихва (0% - 100%)!")]
    public decimal? NewInterestRatePercent { get; set; }

    /// <summary>
    /// Общ срок на новия кредит в месеци.
    /// </summary>
    [Range(1, 2000, ErrorMessage = "Моля въведете нов срок (в месеци)!")]
    public int? NewTermMonths { get; set; }

    /// <summary>
    /// Еднократни разходи/такси при рефинансиране.
    /// </summary>
    [Range(0.0, double.MaxValue, ErrorMessage = "Моля въведете такси за рефинансиране (>= 0)!")]
    public decimal? RefinanceFees { get; set; }
}