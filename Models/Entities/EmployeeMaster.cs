using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("EMPLOYEE_MASTER")]
    public class EmployeeMaster
    {
        [Key]
        [StringLength(20)]
        public string PF_NO { get; set; } = string.Empty;

        public long? SECTION_ID { get; set; }

        // Foreign Key Navigation
        [ForeignKey("SECTION_ID")]
        public virtual Section? Section { get; set; }
    }
}