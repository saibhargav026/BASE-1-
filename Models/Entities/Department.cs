using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("DEPARTMENTS")]
    public class Department
    {
        [Key]
        public long DEPT_ID { get; set; }

        [Required]
        [StringLength(100)]
        public string DEPT_NAME { get; set; } = string.Empty;

        [StringLength(100)]
        public string? DEPT_HEAD { get; set; }

        public DateTime CREATED_AT { get; set; } = DateTime.Now;

        // Navigation property: One Department has many Sections
        public virtual ICollection<Section> Sections { get; set; } = new List<Section>();

    }
}