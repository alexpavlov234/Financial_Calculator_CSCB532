using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;

namespace Financial_Calculator_CSCB532.Classes
{
    public class LeasingInputModel
    {
        #region Validation Constants
        
        // Цена на стоката с ДДС
        public const int StockPriceMin = 100;
        public const int StockPriceMax = 999999999;
        
        // Първоначална вноска
        public const int InitialPaymentMin = 0;
        public const int InitialPaymentMax = 999999999;
        
        // Срок на лизинга в месеци
        public const int LeasingPeriodMin = 1;
        public const int LeasingPeriodMax = 999;
        
        // Месечна вноска
        public const int MonthlyPaymentMin = 0;
        public const int MonthlyPaymentMax = 999;
        
        // Първоначална такса за обработка
        public const int ProcessingFeeMin = 0;
        public const int ProcessingFeeMax = 999;
        
        #endregion

        /// <summary>
        /// Цена на стоката с ДДС
        /// </summary>
        [Range(StockPriceMin, StockPriceMax, ErrorMessage = "Сумата за лизинга трябва да е по - голяма от 100 (в съответната валута)")]
        [Required(ErrorMessage = "Моля въведете цена!")]
        public int StockPriceWithVat { get; set; }
        
        /// <summary>
        /// Първоначална вноска
        /// </summary>
        [Range(InitialPaymentMin, InitialPaymentMax, ErrorMessage = "Моля въведете коректно число за първоначална вноска!")]
        [Required(ErrorMessage = "Моля въведете първоначална вноска!")]
        public int InitialPayment { get; set; }
        
        /// <summary>
        /// Срок на лизинга в месеци
        /// </summary>
        [Range(LeasingPeriodMin, LeasingPeriodMax, ErrorMessage = "Моля въведете коректно число за период!")]
        [Required(ErrorMessage = "Моля въведете срок на лизинга!")]
        public int LeasingPeriodInMonths { get; set; }
        
        /// <summary>
        /// Месечна вноска
        /// </summary>
        [Range(MonthlyPaymentMin, MonthlyPaymentMax, ErrorMessage = "Моля въведете коректно число за месечна вноска!")]
        [Required(ErrorMessage = "Моля въведете месечна вноска!")]
        public int MonthlyPayment { get; set; }

        /// <summary>
        /// Първоначална такса за обработка
        /// </summary>
        [Range(ProcessingFeeMin, ProcessingFeeMax, ErrorMessage = "Моля въведете коректно число за първоначална такса за обработка!")]
        public int InitialProcessingFee { get; set; } = 0;

        /// <summary>
        /// Мерна единица на първоначалната такса за обработка
        /// </summary>
        public Unit InitialProcessingFeeUnit { get; set; } = Unit.Leva;
    }
}
