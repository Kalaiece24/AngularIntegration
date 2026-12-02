using AngularIntegration.Models;
using EmployeeMicroservice.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeMicroservice.Business.Interfaces
{
        public interface IEmployeeService
        {
            Task<Employee> AddEmployeeService(Employee employee);

            Task<List<Employee>> GetAllEmployeesService();

            Task<Employee?> GetEmployeeByIdService(int id);

            Task<bool> UpdateEmployeeService(Employee employee);

            Task<bool> DeleteEmployeeService(int id);

        }
}
