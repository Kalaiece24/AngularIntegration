using AngularIntegration.Data;
using AngularIntegration.Models;
using EmployeeMicroservice.DataAccess.Interfaces;
using EmployeeMicroservice.DataAccess.Models;
using Microsoft.EntityFrameworkCore;


namespace EmployeeMicroservice.DataAccess.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            await _context.employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return employee;
        }
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.employees.ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.employees.FindAsync(id);
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                var employeeExists = await _context.employees
                    .AnyAsync(x => x.Id == employee.Id);

                if (!employeeExists)
                {
                    return false;
                }

                _context.employees.Update(employee);

                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.employees.FindAsync(id);

            if (employee == null)
                return false;

            _context.employees.Remove(employee);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UpdateEmployeePatchAsync(int id,UpdateEmployeePatchDTO employee)
        {
            var existingEmployee = await _context.employees.FindAsync(id);

            if (existingEmployee == null)
            {
                return false;
            }

            if (employee.EmpName != null)
            {
                existingEmployee.EmpName = employee.EmpName;
            }

            if (employee.Department != null)
            {
                existingEmployee.Department = employee.Department;
            }

            if (employee.Salary.HasValue)
            {
                existingEmployee.Salary = employee.Salary.Value;
            }

            if (employee.IsActive.HasValue)
            {
                existingEmployee.IsActive = employee.IsActive.Value;
            }

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
