// BLL (Business Logic Layer)
// Is responsible for the application logic:
// data validation, rules, processing.
// Uses DAL to work with the database.

using ProjectDb.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.Services
{
    public interface IProjectService
    {
        Task<List<Project>> GetAllProjectsAsync();
        Task<Project?> GetProjectByIdAsync(int id);
        Task<List<Project>> GetFilteredProjectsAsync(string sortOrder, string searchString, int? priority, DateTime? startFrom, DateTime? startTo);
        Task<Project> CreateProjectAsync(Project project);
        Task UpdateProjectAsync(Project project);
        Task DeleteProjectAsync(int id);

        Task AddEmployeeToProjectAsync(int projectId, int employeeId);
        Task RemoveEmployeeFromProjectAsync(int projectId, int employeeId);
        Task<List<Employee>> GetProjectEmployeesAsync(int projectId);
    }
}