using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface INetworkService
    {
        Task<List<NetworkInventory>> GetNetworkInventoriesAsync();
        NetworkDashboardStats GetDashboardStats(List<NetworkInventory> data);
        IEnumerable<NetworkInventory> FilterNetworkData(List<NetworkInventory> data, string zoneFilter, string roFilter);
        byte[] GenerateNetworkExcelExport(IEnumerable<NetworkInventory> data);
        Task<bool> AddNetworkInventoryAsync(NetworkInventory record);
        Task<bool> UpdateNetworkInventoryAsync(NetworkInventory record);
        Task<(int SuccessCount, string ErrorMessage)> UploadNetworkExcelAsync(Stream fileStream);
        byte[] GenerateNetworkSampleExcel();

    }
}
