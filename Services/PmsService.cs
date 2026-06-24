using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.DTO;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class PmsService : IPmsService
    {
        private readonly AppDbContext _context;
        public PmsService(AppDbContext context) => _context = context;

        public async Task<List<PmsTicket>> GetAllTicketsAsync()
        {
            return await _context.PmsTickets
                .OrderByDescending(x => x.CREATED_DATE)
                .ToListAsync();
        }

        public PmsDashboardStats GetDashboardStats(List<PmsTicket> tickets)
        {
            var stats = new PmsDashboardStats();
            if (tickets == null || !tickets.Any()) return stats;

            stats.TotalTicketsReceived = tickets.Count;
            stats.TotalReleasedToProd = tickets.Count(x => x.IS_RELEASED_TO_PROD == "Y");

            // Grouping for Pie Chart
            var groups = tickets.GroupBy(x => x.STATUS ?? "Other")
                                .Select(g => new { Label = g.Key, Count = (double)g.Count() })
                                .ToList();

            stats.StatusChartLabels = groups.Select(x => x.Label).ToArray();
            stats.StatusChartData = groups.Select(x => x.Count).ToArray();

            return stats;
        }
    }
}