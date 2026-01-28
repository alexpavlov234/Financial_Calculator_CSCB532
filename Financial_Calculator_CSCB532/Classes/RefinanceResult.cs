namespace Financial_Calculator_CSCB532.Classes;

/// <summary>
/// Резултат от изчисленията на калкулатора за рефинансиране.
/// Съдържа готови за визуализация стойности „преди/след“, спестявания и допълнителни индикатори.
/// </summary>
public sealed class RefinanceResult
{
    /// <summary>
    /// Месечна вноска по текущия кредит (анюитетна).
    /// </summary>
    public decimal OldPayment { get; init; }

    /// <summary>
    /// Месечна вноска по новия кредит (анюитетна).
    /// </summary>
    public decimal NewPayment { get; init; }

    /// <summary>
    /// Месечни спестявания = OldPayment - NewPayment.
    /// Положителна стойност означава, че новият кредит е по-изгоден на месечна база.
    /// </summary>
    public decimal MonthlySavings { get; init; }

    /// <summary>
    /// Еднократни такси при рефинансиране.
    /// </summary>
    public decimal RefinanceFees { get; init; }

    /// <summary>
    /// Период на възвръщаемост в месеци:
    /// Ако няма спестяване или таксите са 0 – стойността е 0.
    /// </summary>
    public int BreakEvenMonths { get; init; }

    /// <summary>
    /// Изминали месеци от отпускането на текущия кредит, изчислени чрез годината на отпускане.
    /// </summary>
    public int ElapsedMonths { get; init; }

    /// <summary>
    /// Оставащи месеци по текущия кредит ограничени до [0..CurrentTermMonths].
    /// </summary>
    public int RemainingMonths { get; init; }

    /// <summary>
    /// Общо спестяване за оставащия срок:
    /// (MonthlySavings * RemainingMonths) - RefinanceFees.
    /// </summary>
    public decimal LifetimeSavings { get; init; }
}