using AngularIntegration.Models;
using EmployeeMicroservice.Business.Interfaces;
using EmployeeMicroservice.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMicroservice.Business.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Employee> AddEmployeeService(Employee employee)
        {
            return await _employeeRepository.AddEmployeeAsync(employee);
        }
        public async Task<List<Employee>> GetAllEmployeesService()
        {
            return await _employeeRepository.GetAllEmployeesAsync();
        }

        public async Task<Employee?> GetEmployeeByIdService(int id)
        {
            return await _employeeRepository.GetEmployeeByIdAsync(id);
        }

        public async Task<bool> UpdateEmployeeService(Employee employee)
        {
            return await _employeeRepository.UpdateEmployeeAsync(employee);
        }

        public async Task<bool> DeleteEmployeeService(int id)
        {
            return await _employeeRepository.DeleteEmployeeAsync(id);
        }
    }
}
