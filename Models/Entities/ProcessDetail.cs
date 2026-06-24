using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("HYPER_AUTOMATION_DETAILS")] // Ensures it finds the right table
    public class ProcessDetail
    {
        [Key] // This tells EF that S_NO is the Primary Key
        public int S_NO { get; set; }

        public string PROCESS_NAME { get; set; } = string.Empty;
        public string DEPARTMENT { get; set; } = string.Empty;
        public string PURPOSE { get; set; } = string.Empty;
        public decimal? MANHOURS_SAVED { get; set; }
        public string? FINANCIAL_YEAR { get; set; }
    }
}