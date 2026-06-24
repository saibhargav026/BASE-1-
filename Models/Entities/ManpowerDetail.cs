using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("MANPOWER_DETAILS")]
    public class ManpowerDetail
    {
        [Key]
        [Column("PF_NO")]
        public string PF_NO { get; set; } = string.Empty;

        public string? NAME { get; set; }
        public string? DEPT_ID { get; set; }
        public string? DEPT_DESC { get; set; }
        public string? SOLE_ID { get; set; }
        public string? LOCATION { get; set; }
        public string? LOCATION_DESC { get; set; }
        public string? BRANCH_TYPE { get; set; }

        // Add these missing properties
        public string? REGION_CODE { get; set; }
        public string? REGION_NAME { get; set; }
        public string? BR_CODE { get; set; }
        public string? BR_NAME { get; set; }
        public string? ZONE_CODE { get; set; }
        public string? ZONE_NAME { get; set; }
        public string? OFFICER_TYPE { get; set; }
        public string? OFFICER_CLERK { get; set; }
        public string? JOB_CODE { get; set; }
        public string? JOB_DESC { get; set; }
        public string? SCALE_CODE { get; set; }
        public string? SCALE_DESC { get; set; }
        public string? SPCL_OFFICER_CODE { get; set; }
        public string? SPCL_OFFICER_DESC { get; set; }
        public string? UBI_RECRUIT_CATG { get; set; }
        public string? GENDER { get; set; }
        public string? CONTACT_NO { get; set; }
        public string? EMAIL_ID { get; set; }
        public string? HR_STATUS { get; set; }
        public string? TEAM_CODE { get; set; }
        public string? TEAM_DESC { get; set; }
    }
}