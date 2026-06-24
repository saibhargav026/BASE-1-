using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IAppInventoryService
    {
        Task<List<ApplicationInventory>> GetApplicationInventoriesAsync();
        AppDashboardStats GetDashboardStats(List<ApplicationInventory> data);
        IEnumerable<ApplicationInventory> FilterApps(List<ApplicationInventory> data, string critFilter, string hostFilter);
        byte[] GenerateAppExcelExport(IEnumerable<ApplicationInventory> data);
    }
}
