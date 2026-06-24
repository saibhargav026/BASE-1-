using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("SMS_EXPENDITURE")]
    public class SmsExpenditure
    {
        [Key]
        public int S_NO { get; set; }
        public string? MONTH_NAME { get; set; } // Separate column
        public int YEAR_VAL { get; set; }        // Separate column
        public long? SMS_SENT { get; set; }
        public decimal? EXPENDITURE_INCURRED { get; set; }
        public decimal? INCOME_EARNED { get; set; }
        public decimal? PROFIT_LOSS { get; set; }
        public DateTime? CREATED_AT { get; set; }
    }
}