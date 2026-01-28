namespace Financial_Calculator_CSCB532.Classes
{
    /// <summary>
    /// Service за изчисляване на ГПР, общо изплатена сума и такси за лизинг
    /// </summary>
    public class LeasingCalculatorService
    {
        /// <summary>
        /// Изчислява таксите на база входните данни
        /// </summary>
        /// <param name="model">Модел с входни данни за лизинга</param>
        /// <returns>Стойност на таксите в лева</returns>
        public decimal CalculateTaxes(LeasingInputModel model)
        {
            if (model.InitialProcessingFee <= 0)
                return 0;

            return model.InitialProcessingFeeUnit switch
            {
                Unit.Leva => model.InitialProcessingFee,
                Unit.Percent => (model.StockPriceWithVat * (model.InitialProcessingFee / 100.00m)),
                _ => 0
            };
        }

        /// <summary>
        /// Изчислява общо изплатената сума с такси
        /// </summary>
        /// <param name="model">Модел с входни данни за лизинга</param>
        /// <param name="taxes">Предварително изчислени такси</param>
        /// <returns>Общо изплатена сума</returns>
        public decimal CalculateTotalPaidWithTaxes(LeasingInputModel model, decimal taxes)
        {
            return model.MonthlyPayment * model.LeasingPeriodInMonths + model.InitialPayment + taxes;
        }

        /// <summary>
        /// Изчислява ГПР (Годишен процентен разход)
        /// </summary>
        /// <param name="model">Входен модел с данни за лизинга</param>
        /// <returns>Резултат от изчислението</returns>
        public LeasingCalculationResult Calculate(LeasingInputModel model)
        {
            decimal taxes = CalculateTaxes(model);
            decimal totalPaidWithTaxes = CalculateTotalPaidWithTaxes(model, taxes);
            decimal apr = CalculateApr(model, taxes);

            return new LeasingCalculationResult
            {
                Apr = apr,
                TotalPaidWithTaxes = totalPaidWithTaxes,
                Taxes = taxes
            };
        }

        /// <summary>
        /// Изчислява ГПР чрез метода на двоичното търсене
        /// </summary>
        private decimal CalculateApr(LeasingInputModel model, decimal taxes)
        {
            decimal presentValueOfDrawdowns = model.StockPriceWithVat;
            decimal min = 0m;
            decimal max = 1m;
            decimal apr = 0m;
            const decimal maxAprRate = 1_000_000_000_000m;

            decimal presentValueOfRepaymentsAtMax = CalculateRepayments(model, max, taxes);
            while (presentValueOfRepaymentsAtMax > presentValueOfDrawdowns && max < maxAprRate)
            {
                max *= 2m;
                presentValueOfRepaymentsAtMax = CalculateRepayments(model, max, taxes);
            }

            while ((max - min) > 0.00001m)
            {
                apr = (min + max) / 2;
                decimal presentValueOfRepayments = CalculateRepayments(model, apr, taxes);

                if (presentValueOfRepayments > presentValueOfDrawdowns)
                {
                    min = apr;
                }
                else
                {
                    max = apr;
                }
            }

            return apr * 100.00m;
        }

        /// <summary>
        /// Изчислява сумата на погасителните вноски и разходи
        /// </summary>
        /// <param name="model">Mодел с входни данни за лизинга</param>
        /// <param name="apr">Примерна стойност на ГПР</param>
        /// <param name="taxes">Такси</param>
        /// <returns>Сума на погасителните вноски и разходи</returns>
        public decimal CalculateRepayments(LeasingInputModel model, decimal apr, decimal taxes)
        {
            decimal presentValueOfRepayments = taxes + model.InitialPayment;
            for (int i = 1; i <= model.LeasingPeriodInMonths; i++)
            {
                // TODO: Да проверя прецизността
                presentValueOfRepayments += (decimal)(model.MonthlyPayment / Math.Pow((double)(1 + apr), i / 12.0));
            }

            return presentValueOfRepayments;
        }
    }

    /// <summary>
    /// Резултат от изчислението на лизинга
    /// </summary>
    public class LeasingCalculationResult
    {
        /// <summary>
        /// Годишен процентен разход
        /// </summary>
        public decimal Apr { get; set; }

        /// <summary>
        /// Общо изплатено с такси
        /// </summary>
        public decimal TotalPaidWithTaxes { get; set; }

        /// <summary>
        /// Такси
        /// </summary>
        public decimal Taxes { get; set; }
    }
}
