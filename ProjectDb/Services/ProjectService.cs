// BLL (Business Logic Layer)
// Is responsible for the application logic:
// data validation, rules, processing.
// Uses DAL to work with the database.

using ProjectDb.DAL.Repositories;
using ProjectDb.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public Task<List<Project>> GetAllProjectsAsync() => _projectRepository.GetAllAsync();

        public Task<Project?> GetProjectByIdAsync(int id) => _projectRepository.GetByIdAsync(id);

        public Task<List<Project>> GetFilteredProjectsAsync(string sortOrder, string searchString, int? priority, DateTime? startFrom, DateTime? startTo)
            => _projectRepository.GetFilteredAsync(sortOrder, searchString, priority, startFrom, startTo);

        public async Task<Project> CreateProjectAsync(Project project)
        {
            // Простейшие проверки
            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ArgumentException("Название проекта обязательно.");
            if (project.StartDate > project.EndDate)
                throw new ArgumentException("Дата начала не может быть позже даты окончания.");

            await _projectRepository.AddAsync(project);
            return project;
        }

        public async Task UpdateProjectAsync(Project project)
        {
            if (!await _projectRepository.ExistsAsync(project.Id))
                throw new KeyNotFoundException("Проект не найден.");
            await _projectRepository.UpdateAsync(project);
        }

        public async Task DeleteProjectAsync(int id) => await _projectRepository.DeleteAsync(id);

        public async Task AddEmployeeToProjectAsync(int projectId, int employeeId)
        {
            await _projectRepository.AddEmployeeToProjectAsync(projectId, employeeId);
        }

        public async Task RemoveEmployeeFromProjectAsync(int projectId, int employeeId)
        {
            await _projectRepository.RemoveEmployeeFromProjectAsync(projectId, employeeId);
        }

        public async Task<List<Employee>> GetProjectEmployeesAsync(int projectId)
        {
            return await _projectRepository.GetProjectEmployeesAsync(projectId);
        }
    }
}