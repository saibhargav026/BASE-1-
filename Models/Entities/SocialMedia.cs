using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("SOCIAL_MEDIA")]
    public class SocialMedia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int POST_ID { get; set; } // Assuming an Identity/Sequence column
        public string? POSTED_BY { get; set; }
        public DateTime? DATE_POSTED { get; set; }
        [Column("SHARED_WITH_TEAM_ON")]
        public DateTime? SHARED_WITH_TEAM_ON { get; set; }
        public string? DEPARTMENT { get; set; }
        public string? CM { get; set; }
        public string? AGM { get; set; }
        public string? DGM { get; set; }
        public string? STATUS { get; set; }
        public string? TEAM_RESPONSE { get; set; }
        public string? TEAM_COMMENT_FB { get; set; }
        [Column("SCREENSHOT")]
        public string? SCREENSHOT { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CREATED_AT { get; set; } = DateTime.Now;

        [Column("ISSUE_REPORTED")]
        public string? ISSUE_REPORTED { get; set; }
    }
}