// DAL (Data Access Layer)
// Is responsible for working with the database:
// getting, saving and deleting data.
// There is no business logic here.

using Microsoft.EntityFrameworkCore;
using ProjectDb.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectDb.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AddDBContext _context;

        public EmployeeRepository(AddDBContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<List<Employee>> SearchByNameAsync(string term)
        {
            return await _context.Employees
                .Where(e => e.LastName.Contains(term) ||
                            e.FirstName.Contains(term) ||
                            (e.MiddleName != null && e.MiddleName.Contains(term)))
                .Take(10) 
                .ToListAsync();
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }

        public async Task<bool> IsManagerAsync(int id)
        {
            return await _context.Projects.AnyAsync(p => p.ManagerId == id);
        }
    }
}