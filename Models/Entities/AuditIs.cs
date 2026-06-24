using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DIT_DIARY_PORTAL.Models.Entities
{
    [Table("AUDIT_IS")]
    public class AuditIs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("S_NO")]
        public int S_NO { get; set; }

        [Column("BRAN_NAME")]
        public string? BRAN_NAME { get; set; }

        [Column("BRAN_CODE")]
        public string? BRAN_CODE { get; set; }

        [Column("BRAN_PHASE")]
        public int? BRAN_PHASE { get; set; }

        [Column("APTH_AUDPT")]
        public int? APTH_AUDPT { get; set; }

        [Column("APPD_PROD_CODE")]
        public string? APPD_PROD_CODE { get; set; }

        [Column("PROD_DESC")]
        public string? PROD_DESC { get; set; }

        [Column("APAD_COMM")]
        public string? APAD_COMM { get; set; }

        [Column("APAD_IP_ADDRESS")]
        public string? APAD_IP_ADDRESS { get; set; }

        [Column("APTH_RISK")]
        public string? APTH_RISK { get; set; }

        [Column("APAD_POTENCOMM")]
        public string? APAD_POTENCOMM { get; set; }

        [Column("APAD_RECOMCOMM")]
        public string? APAD_RECOMCOMM { get; set; }

        // --- DIT Section ---
        [Column("PENDING_AT_DIT_MAKER")]
        public string? PENDING_AT_DIT_MAKER { get; set; }

        [Column("PENDING_AT_DIT_CHECKER")]
        public string? PENDING_AT_DIT_CHECKER { get; set; }
        // --- IT Section ---
        [Column("PENDING_AT_IT_MAKER")]
        public string? PENDING_AT_IT_MAKER { get; set; }

        [Column("IT_COMP_MKR_TIME")]
        public string? IT_COMP_MKR_TIME { get; set; }

        [Column("PENDING_AT_IT_CHECKER")]
        public string? PENDING_AT_IT_CHECKER { get; set; }

        [Column("IT_COMP_CHKR_TIME")]
        public string? IT_COMP_CHKR_TIME { get; set; }

        // --- CAID Section ---
        [Column("PENDING_AT_CAID_MAKER")]
        public string? PENDING_AT_CAID_MAKER { get; set; }

        [Column("CAID_COMM_MKR_TIME")]
        public string? CAID_COMM_MKR_TIME { get; set; }

        [Column("PENDING_AT_CAID_CHECKER")]
        public string? PENDING_AT_CAID_CHECKER { get; set; }

        [Column("CAID_COMM_CHKR_TIME")]
        public string? CAID_COMM_CHKR_TIME { get; set; }

        [Column("STATUS")]
        public string? STATUS { get; set; }

        [Column("VERTICAL")]
        public string? VERTICAL { get; set; }

        [Column("CM")]
        public string? CM { get; set; }

        [Column("AGM")]
        public string? AGM { get; set; }
        [Column("BAD_AUDCMCCDT")]
        public string? BAD_AUDCMCCDT { get; set; } // Change from DateTime? to string?

        [Column("AUDIT_REPORT_RELEASE_DATE")]
        public string? AUDIT_REPORT_RELEASE_DATE { get; set; } // Change to string?

        [Column("DIT_COMP_MKR_TIME")]
        public string? DIT_COMP_MKR_TIME { get; set; } // Change to string?

        [Column("DIT_COMP_CHKR_TIME")]
        public string? DIT_COMP_CHKR_TIME { get; set; }
    }
}