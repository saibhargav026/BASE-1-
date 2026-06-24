using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("APPLICATION_INVENTORY", Schema = "DIT_DIARY")]
    public class ApplicationInventory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("S_NO")]
        public decimal S_NO { get; set; }

        [Column("APPLICATION_NAME")]
        public string APPLICATION_NAME { get; set; } = string.Empty;

        [Column("CRITICALITY")]
        public string CRITICALITY { get; set; } = string.Empty;

        [Column("UPTIME_CATEGORY")]
        public string UPTIME_CATEGORY { get; set; } = string.Empty;

        [Column("DAILY_TRANSACTIONS")]
        public decimal? DAILY_TRANSACTIONS { get; set; }

        [Column("AVG_MEMORY_UTILIZATION_PCT")]
        public decimal? AVG_MEMORY_UTILIZATION_PCT { get; set; }

        [Column("AVG_CPU_UTILIZATION_PCT")]
        public decimal? AVG_CPU_UTILIZATION_PCT { get; set; }

        [Column("HOSTING_TYPE")]
        public string HOSTING_TYPE { get; set; } = string.Empty;
    }
}