// DAL (Data Access Layer)
// Is responsible for working with the database:
// getting, saving and deleting data.
// There is no business logic here.


using Microsoft.EntityFrameworkCore;
using ProjectDb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectDb.DAL.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AddDBContext _context;

        public ProjectRepository(AddDBContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Manager)
                .Include(p => p.ProjectEmployees)
                    .ThenInclude(pe => pe.Employee)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Manager)
                .Include(p => p.ProjectEmployees)
                    .ThenInclude(pe => pe.Employee)
                .Include(p => p.Documents)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Project>> GetFilteredAsync(string sortOrder, string searchString, int? priority, DateTime? startFrom, DateTime? startTo)
        {
            var projects = _context.Projects
                .Include(p => p.Manager)
                .Include(p => p.ProjectEmployees)
                    .ThenInclude(pe => pe.Employee)
                .AsQueryable();

            // Filtering by name or company
            if (!string.IsNullOrEmpty(searchString))
            {
                projects = projects.Where(p =>
                    p.Name.Contains(searchString) ||
                    p.CustomerCompanyName.Contains(searchString) ||
                    p.ContractorCompanyName.Contains(searchString));
            }

            // Filter by priority
            if (priority.HasValue)
            {
                projects = projects.Where(p => p.Priority == priority.Value);
            }

            // Filter by start date range
            if (startFrom.HasValue)
            {
                projects = projects.Where(p => p.StartDate >= startFrom.Value);
            }
            if (startTo.HasValue)
            {
                projects = projects.Where(p => p.StartDate <= startTo.Value);
            }

            // Sorting
            projects = sortOrder switch
            {
                "name_desc" => projects.OrderByDescending(p => p.Name),
                "priority" => projects.OrderBy(p => p.Priority),
                "priority_desc" => projects.OrderByDescending(p => p.Priority),
                "startdate" => projects.OrderBy(p => p.StartDate),
                "startdate_desc" => projects.OrderByDescending(p => p.StartDate),
                _ => projects.OrderBy(p => p.Name), 
            };

            return await projects.AsNoTracking().ToListAsync();
        }

        public async Task AddAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Projects.AnyAsync(p => p.Id == id);
        }

        // ----------------- Performers -----------------
        public async Task AddEmployeeToProjectAsync(int projectId, int employeeId)
        {
            var exists = await _context.ProjectEmployees
                .AnyAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId);
            if (!exists)
            {
                _context.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = projectId,
                    EmployeeId = employeeId
                });
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveEmployeeFromProjectAsync(int projectId, int employeeId)
        {
            var pe = await _context.ProjectEmployees
                .FirstOrDefaultAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId);
            if (pe != null)
            {
                _context.ProjectEmployees.Remove(pe);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Employee>> GetProjectEmployeesAsync(int projectId)
        {
            return await _context.ProjectEmployees
                .Where(pe => pe.ProjectId == projectId)
                .Select(pe => pe.Employee)
                .ToListAsync();
        }
    }
}