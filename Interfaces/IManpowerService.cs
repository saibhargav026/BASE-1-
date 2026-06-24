using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IManpowerService
    {
        Task<List<ManpowerDetail>> GetAllStaffAsync();
        ManpowerDashboardStats GetDashboardStats(List<ManpowerDetail> data);
        IEnumerable<ManpowerDetail> FilterStaff(List<ManpowerDetail> data, string search, string zone, string dept, string scale);
        byte[] GenerateManpowerExcel(IEnumerable<ManpowerDetail> data);
        Task<(int SuccessCount, string ErrorMessage)> UploadManpowerExcelAsync(Stream fileStream);
        byte[] GenerateManpowerTemplate();
    }

}