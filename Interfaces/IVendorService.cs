using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IVendorService
    {
        Task<List<FmsDetail>> GetFmsDetailsAsync();
        Task<List<AmcAts>> GetAmcAtsAsync();
        VendorDashboardStats GetDashboardStats(List<FmsDetail> fms, List<AmcAts> amc, string currentView);
        byte[] GenerateVendorExcelExport(List<FmsDetail> fms, List<AmcAts> amc, string currentView);
        IEnumerable<AmcAts> FilterAmcAts(
        List<AmcAts> entries,
        string search,
        string department = "All",
        string section = "All");
    }
}
