// BLL (Business Logic Layer)
// Is responsible for the application logic:
// data validation, rules, processing.
// Uses DAL to work with the database.

using ProjectDb.DAL.Repositories;
using ProjectDb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetByIdAsync(id);
        }

        public async Task<List<Employee>> SearchEmployeesAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<Employee>();
            return await _employeeRepository.SearchByNameAsync(term.Trim());
        }

        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            // Example of a business rule: checking required fields
            if (string.IsNullOrWhiteSpace(employee.LastName) ||
                string.IsNullOrWhiteSpace(employee.FirstName) ||
                string.IsNullOrWhiteSpace(employee.Email))
                throw new ArgumentException("Фамилия, имя и email обязательны для заполнения.");

            // Email uniqueness verification is already implemented at the DAL (unique index) level,
            // but you can add additional verification
            // (for example, try to find an existing employee with such an email address)
            // Here we will omit for brevity, since the database guarantees uniqueness.

            await _employeeRepository.AddAsync(employee);
            return employee;
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            if (!await _employeeRepository.ExistsAsync(employee.Id))
                throw new KeyNotFoundException("Сотрудник не найден.");

            await _employeeRepository.UpdateAsync(employee);
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            // Here you can add a check to see if the employee is the head of a project.
            // For now, let's leave it as it is, when deleted, the cascade will only work on ProjectEmployees (performers)

            if (await _employeeRepository.IsManagerAsync(id))
                throw new InvalidOperationException("Сотрудник назначен руководителем одного или нескольких проектов. Сначала смените руководителя в этих проектах или удалите их.");

            await _employeeRepository.DeleteAsync(id);
        }

      
    }
}