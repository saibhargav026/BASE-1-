namespace DIT_DIARY_PORTAL.Models.DTO
{
    public class AuditDetailDto
    {
        public int S_NO { get; set; }
        public string? VERTICAL { get; set; }
        public string? TEAM { get; set; }
        public DateTime? DATE_OF_ENTRY { get; set; }

        // Add this line to fix the first error
        public DateTime? REPORT_RELEASE_DATE { get; set; }

        public int TOTAL { get; set; }
        public int OPEN { get; set; }
        public int CLOSED { get; set; }
        public string? RISK_LEVEL { get; set; }
        public string? STATUS { get; set; }
        public string? AUDIT_COMMENT { get; set; }
        public string? PROD_DESC { get; set; }
    }
}