using AngularIntegration.Models;
using EmployeeMicroservice.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AngularIntegration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(Employee employee)
        {
            var result = await _employeeService.AddEmployeeService(employee);

            return Ok(result.Id);
        }

        // GET: api/Employee
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesService();

            return Ok(employees);
        }

        // GET: api/Employee/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdService(id);

            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(employee);
        }

        // PUT: api/Employee/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(Employee employee)
        {
            try
            {
                var result = await _employeeService.UpdateEmployeeService(employee);

                if (!result)
                {
                    return NotFound($"Employee ID {employee.Id} not found.");
                }

                return Ok("Employee updated successfully.");
            }
            catch (Exception )
            {
                return StatusCode(500, "An error occurred while updating employee.");
            }
        }

        // DELETE: api/Employee/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteEmployeeService(id);

            if (!result)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return NoContent();
        }
    }
}
