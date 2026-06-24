using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("SECTIONS")]
    public class Section
    {
        [Key]
        public long SECTION_ID { get; set; }

        [Required]
        [StringLength(100)]
        public string NAME { get; set; } = string.Empty;

        [StringLength(500)]
        public string? DESCRIPTION { get; set; }

        [StringLength(100)]
        public string? TEAM_LEAD { get; set; }

        [StringLength(100)]
        public string? AGM { get; set; }

        [StringLength(100)]
        public string? DGM { get; set; }

        [StringLength(100)]
        public string? GM { get; set; }

        [StringLength(100)]
        public string? CGM { get; set; }

        [StringLength(100)]
        public string? CTO { get; set; }

        public long? DEPT_ID { get; set; }

        public DateTime CREATED_AT { get; set; } = DateTime.Now;

        public DateTime? UPDATED_AT { get; set; }

        // Navigation property: Link back to the parent Department
        [ForeignKey("DEPT_ID")]
        public virtual Department? Department { get; set; }

        // Navigation property: A section has many employees
        public virtual ICollection<EmployeeMaster> Employees { get; set; } = new List<EmployeeMaster>();
    }
}