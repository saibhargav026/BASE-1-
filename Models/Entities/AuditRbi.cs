using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("AUDIT_RBI")]
    public class AuditRbi
    {
        [Key]
        [Column("S_NO")]
        public int S_NO { get; set; }

        [Column("TYPE_OF_AUDIT")]
        public string? TYPE_OF_AUDIT { get; set; }

        [Column("VERTICAL")]
        public string? VERTICAL { get; set; }

        [Column("TEAM")]
        public string? TEAM { get; set; }

        [Column("DATE_OF_ENTRY")]
        public DateTime? DATE_OF_ENTRY { get; set; }

        [Column("TOTAL")]
        public int TOTAL { get; set; }

        [Column("OPEN")]
        public int OPEN { get; set; }

        [Column("CLOSED")]
        public int CLOSED { get; set; }
    }
}