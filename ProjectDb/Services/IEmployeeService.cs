// BLL (Business Logic Layer)
// Is responsible for the application logic:
// data validation, rules, processing.
// Uses DAL to work with the database.

using ProjectDb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeByIdAsync(int id);
        Task<List<Employee>> SearchEmployeesAsync(string term);
        Task<Employee> CreateEmployeeAsync(Employee employee);
        Task UpdateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int id);
    }
}