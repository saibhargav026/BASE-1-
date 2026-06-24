using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface ISmsService
    {
        Task<List<SmsExpenditure>> GetSmsExpendituresAsync();
        // Updated to include viewType
        SmsDashboardStats GetDashboardStats(List<SmsExpenditure> data, string yearFilter, string viewType);
        IEnumerable<SmsExpenditure> FilterSmsData(List<SmsExpenditure> data, string yearFilter, string monthFilter);
        byte[] GenerateSmsExcelExport(IEnumerable<SmsExpenditure> data);
        Task<(int SuccessCount, string ErrorMessage)> UploadSmsExcelAsync(Stream fileStream);
        byte[] GenerateSmsSampleExcel();
        SmsDashboardStats GetDashboardStats(List<SmsExpenditure> data, string yearFilter, string viewType, string monthFilter);
    }
}