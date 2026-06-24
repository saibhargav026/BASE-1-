using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("PMS_TICKET_STATUS")]
    public class PmsTicket
    {
        [Key]
        public int SNO { get; set; }
        public string TICKET_ID { get; set; } = null!;
        public string? PROJECT_NAME { get; set; }
        public string? PROJECT_OWNER { get; set; }
        public string? STATUS { get; set; }
        public string IS_RELEASED_TO_PROD { get; set; } = "N"; // 'Y' or 'N'
        public DateTime? CREATED_DATE { get; set; }
    }
}