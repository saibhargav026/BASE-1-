using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("AMC_ATS")]
    public class AmcAts
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("S_NO")]
        public decimal S_NO { get; set; }

        [Column("TEAM_NAME")]
        public string? TEAM_NAME { get; set; }

        [Column("ITEM_DETAIL")]
        public string? ITEM_DETAIL { get; set; }

        // New Columns Added Below
        [Column("DEPARTMENT")]
        public string? DEPARTMENT { get; set; }

        [Column("SECTION")]
        public string? SECTION { get; set; }

        [Column("AMC_ATC")]
        public string? AMC_ATC { get; set; }

        [Column("AMC_ATS_VENDOR")]
        public string? AMC_ATS_VENDOR { get; set; }

        [Column("AMC_ATS_COST")]
        public decimal? AMC_ATS_COST { get; set; }

        [Column("CONTRACT")]
        public string? CONTRACT { get; set; }

        [Column("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [Column("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [Column("REMARKS")]
        public string? REMARKS { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CREATED_AT { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UPDATED_AT { get; set; }
    }
}