using AngularIntegration.Models;
using EmployeeMicroservice.DataAccess.Models;

namespace EmployeeMicroservice.Business.Interfaces
{
    public interface IEmployeeService
    {
        Task<Employee> AddEmployeeService(Employee employee);

        Task<List<Employee>> GetAllEmployeesService();

        Task<Employee?> GetEmployeeByIdService(int id);

        Task<bool> UpdateEmployeeService(Employee employee);

        Task<bool> DeleteEmployeeService(int id);

        Task<bool> UpdateEmployeePatchService(int id, UpdateEmployeePatchDTO employee);

    }
}
