using DIT_DIARY_PORTAL.Models.DTO; // Ensure this using directive is present

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IAuditService
    {
        // Method must end with a semicolon in an interface
        Task<AuditSummaryDto> GetAuditSummaryByTypeAsync(string auditType);
        //Task<AuditSummaryDto> GetRbiAuditSummaryAsync();

        // Add this line to resolve the compiler error
        Task<List<AuditDetailDto>> GetRbiAuditDetailsAsync();
        byte[] GenerateRbiAuditExcelExport(IEnumerable<AuditDetailDto> data);
        byte[] GenerateRbiAuditTemplate(); // For Download Sample
        Task<bool> UploadRbiAuditDataAsync(Stream fileStream); // For Upload
        Task<AuditSummaryDto> GetSummaryByTypeAsync(string auditType);
        Task<List<AuditDetailDto>> GetDetailsByTypeAsync(string auditType);
        byte[] GenerateIsAuditTemplate();
        Task<bool> UploadIsAuditDataAsync(Stream fileStream);
        byte[] ExportDetailsToExcel(IEnumerable<AuditDetailDto> data, string auditType);
        Task<AuditSummaryDto> GetIsAuditDashboardDataAsync();
    }
}