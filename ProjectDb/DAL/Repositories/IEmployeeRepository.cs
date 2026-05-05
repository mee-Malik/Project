// DAL (Data Access Layer)
// Is responsible for working with the database:
// getting, saving and deleting data.
// There is no business logic here.

using ProjectDb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.DAL.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<List<Employee>> SearchByNameAsync(string term); 
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        Task<bool> IsManagerAsync(int id);
    }
}