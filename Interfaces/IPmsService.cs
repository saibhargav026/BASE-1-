using DIT_DIARY_PORTAL.Models.Entities;
using DIT_DIARY_PORTAL.Models.DTO;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface IPmsService
    {
        Task<List<PmsTicket>> GetAllTicketsAsync();
        PmsDashboardStats GetDashboardStats(List<PmsTicket> tickets);
    }
}