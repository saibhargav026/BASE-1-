using DIT_DIARY_PORTAL.Models.Entities;
using DIT_DIARY_PORTAL.Models.DTO;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IHyperAutoService
    {
        Task<List<ProcessDetail>> GetAllProcessesAsync();
        HyperAutoDashboardStats GetDashboardStats(List<ProcessDetail> data);
        byte[] GenerateSampleExcel();
        Task<(int SuccessCount, string ErrorMessage)> UploadExcelAsync(Stream fileStream);
    }
}