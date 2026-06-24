using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DIT_DIARY_PORTAL.Services
{
    public class TeamManagementService : ITeamManagementService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TeamManagementService> _logger;

        public TeamManagementService(AppDbContext context, ILogger<TeamManagementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _context.Departments.AsNoTracking().ToListAsync();
        }

        public async Task<List<Section>> GetSectionsAsync()
        {
            // Eagerly load Department for the table view
            return await _context.Sections
                .Include(s => s.Department)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<EmployeeMaster>> GetEmployeesAsync()
        {
            // Eagerly load the full chain: Employee -> Section -> Department
            return await _context.EmployeeMasters
                .Include(e => e.Section)
                .ThenInclude(s => s.Department)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddEntityAsync(object entity)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEntityAsync(object entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEntityAsync(object entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
