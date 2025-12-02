using Application.Contracts;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace SalaryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int employeeId)
        {
            try
            {
                Employee employee = await _employeeService.GetAsync(employeeId);

                if (employee == null)
                    return NotFound();

                return Ok(employee);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {exception.Message}");
            }
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetRange()
        {
            try
            {
                List<Employee> employees = await _employeeService.GetAllAsync();

                if (employees == null || employees.Count == 0)
                    return NotFound();

                return Ok(employees);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {exception.Message}");
            }
        }
    }
}