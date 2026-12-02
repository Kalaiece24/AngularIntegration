using AngularIntegration.Models;
using EmployeeMicroservice.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMicroservice.DataAccess.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee> AddEmployeeAsync(Employee employee);

        Task<List<Employee>> GetAllEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task<bool> UpdateEmployeeAsync(Employee employee);

        Task<bool> DeleteEmployeeAsync(int id);

        Task<bool> UpdateEmployeePatchAsync(int id, UpdateEmployeePatchDTO employee);
    }
}
