using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("FMS_DETAILS", Schema = "DIT_DIARY")]
    public class FmsDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("S_NO")]
        public decimal S_NO { get; set; }

        [Column("TEAM_NAME")]
        [StringLength(200)]
        public string? TEAM_NAME { get; set; }

        [Column("VENDOR_NAME")]
        [StringLength(200)]
        public string? VENDOR_NAME { get; set; }

        [Column("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [Column("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [Column("COST")]
        public decimal? COST { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CREATED_AT { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UPDATED_AT { get; set; }
    }
}