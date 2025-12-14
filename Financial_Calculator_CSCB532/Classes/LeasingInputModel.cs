using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;

namespace Financial_Calculator_CSCB532.Classes
{
    public class LeasingInputModel
    {
        /// <summary>
        /// Цена на стоката с ДДС
        /// </summary>
        [Range(100, 999999999, ErrorMessage = "Сумата за лизинга трябва да е по - голяма от 100 (в съответната валута)")]
        [Required(ErrorMessage = "Моля въведете цена!")]
        public int StockPriceWithVat { get; set; }
        
        /// <summary>
        /// Първоначална вноска
        /// </summary>
        [Range(0, 999999999, ErrorMessage = "Моля въведете коректно число за първоначална вноска!")]
        [Required(ErrorMessage = "Моля въведете първоначална вноска!")]
        public int InitialPayment { get; set; }
        
        /// <summary>
        /// Срок на лизинга в месеци
        /// </summary>
        [Range(1, 999, ErrorMessage = "Моля въведете коректно число за период!")]
        [Required(ErrorMessage = "Моля въведете срок на лизинга!")]
        public int LeasingPeriodInMonths { get; set; }
        
        /// <summary>
        /// Месечна вноска
        /// </summary>
        [Range(0, 999, ErrorMessage = "Моля въведете коректно число за месечна вноска!")]
        [Required(ErrorMessage = "Моля въведете месечна вноска!")]
        public int MonthlyPayment { get; set; }

        /// <summary>
        /// Първоначална такса за обработка
        /// </summary>
        [Range(0, 999, ErrorMessage = "Моля въведете коректно число за първоначална такса за обработка!")]
        public int InitialProcessingFee { get; set; } = 0;

        /// <summary>
        /// Мерна единица на първоначалната такса за обработка
        /// </summary>
        public Unit InitialProcessingFeeUnit { get; set; } = Unit.Leva;
    }
}
