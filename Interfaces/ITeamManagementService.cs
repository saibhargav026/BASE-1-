using DIT_DIARY_PORTAL.Models.Entities;

namespace DIT_DIARY_PORTAL.Interfaces
{
    public interface ITeamManagementService
    {
        Task<List<Department>> GetDepartmentsAsync();
        Task<List<Section>> GetSectionsAsync();
        Task<List<EmployeeMaster>> GetEmployeesAsync();

        // Generic CRUD to handle different entity types
        Task AddEntityAsync(object entity);
        Task UpdateEntityAsync(object entity);
        Task DeleteEntityAsync(object entity);
    }
}
