using Application.Contracts;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using OvertimePolicies.Shared;
using SalaryManagementAPI.Contracts.Requests;
using SalaryManagementAPI.Contracts.Responses;
using SalaryManagementAPI.ModelBinders;
using SalaryManagementAPI.Shared;

namespace SalaryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/salary")]
    public class SalaryController : ControllerBase
    {
        private readonly ICompensationService _compensationService;
        private readonly IEmployeeService _employeeService;
        public SalaryController(ICompensationService compensationService, IEmployeeService employeeService)
        {
            _compensationService = compensationService;
            _employeeService = employeeService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(int employeeId, DateTime date)
        {
            try
            {
                Compensation compensation = await _compensationService.GetAsync(employeeId, date);

                if (compensation == null)
                    return NotFound();

                return Ok(compensation);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {exception.Message}");
            }
        }
        [HttpGet("getPayloadFormats")]
        public IActionResult GetPayloadFormats()
        {
            return Ok(Enum.GetNames(typeof(PayloadFormat)).ToList());
        }
        [HttpGet("getOvertimeTypes")]
        public IActionResult GetOvertimeTypes()
        {
            return Ok(Enum.GetNames(typeof(OvertimeType)).ToList());
        }
        [HttpGet("getRange")]
        public async Task<IActionResult> GetRange(int employeeId, DateTime startDate, DateTime endDate)
        {
            try
            {
                List<Compensation> compensationList = await _compensationService.GetRangeAsync(employeeId, startDate, endDate);
                if (compensationList == null || compensationList.Count == 0)
                    return NotFound();

                Employee employee = await _employeeService.GetAsync(employeeId);

                List<EmployeeWithCompensationResponse> responseList = compensationList
                    .Select(c => new EmployeeWithCompensationResponse
                    {
                        EmployeeId = employee.Id,
                        FullName = $"{employee.FirstName} {employee.LastName}",
                        BasePay = c.BasePay,
                        SignOnBonus = c.SignOnBonus,
                        TransportationAllowance = c.TransportationAllowance,
                        Date = c.Date,
                        CalculatedSalary = c.CalculatedSalary
                    })
                    .ToList();

                return Ok(responseList);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {exception.Message}");
            }
        }
        [HttpPost("{payloadFormat}/create")]
        public async Task<IActionResult> Add(PayloadFormat payloadFormat, [FromBody][ModelBinder(BinderType = typeof(DynamicFormatModelBinder))] SalaryAddRequest salaryAddRequest)
        {
            if (salaryAddRequest == null)
                return BadRequest("Invalid request payload. Please ensure all required fields are provided and correctly formatted.");

            try
            {
                Employee employee = await _employeeService.GetAsync(salaryAddRequest.FirstName, salaryAddRequest.LastName);
                Compensation compensation = new()
                {
                    EmployeeId = employee.Id,
                    BasePay = salaryAddRequest.BasePay,
                    SignOnBonus = salaryAddRequest.SignOnBonus,
                    TransportationAllowance = salaryAddRequest.TransportationAllowance,
                    Date = salaryAddRequest.Date,
                    OvertimeHours = salaryAddRequest.OvertimeHours
                };
                compensation = await _compensationService.AddAsync(compensation, salaryAddRequest.OvertimeType);

                EmployeeWithCompensationResponse compensationResponse = new()
                {
                    EmployeeId = employee.Id,
                    FullName = $"{employee.FirstName} {employee.LastName}",
                    BasePay = compensation.BasePay,
                    SignOnBonus = compensation.SignOnBonus,
                    TransportationAllowance = compensation.TransportationAllowance,
                    Date = compensation.Date,
                    CalculatedSalary = compensation.CalculatedSalary
                };

                return CreatedAtAction(
                    nameof(Get),
                    new { employeeId = compensation.EmployeeId, date = compensation.Date },
                    compensationResponse);

            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(exception.Message);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {exception.Message}");
            }
        }
        [HttpPut("{payloadFormat}/update")]
        public async Task<IActionResult> Update(PayloadFormat payloadFormat, [FromBody][ModelBinder(BinderType = typeof(DynamicFormatModelBinder))] SalaryUpdateRequest salaryUpdateRequest)
        {
            if (salaryUpdateRequest == null)
                return BadRequest("Invalid request payload. Please ensure all required fields are provided and correctly formatted.");

            try
            {
                Compensation compensation1 = new()
                {
                    Id = salaryUpdateRequest.Id,
                    BasePay = salaryUpdateRequest.BasePay,
                    SignOnBonus = salaryUpdateRequest.SignOnBonus,
                    TransportationAllowance = salaryUpdateRequest.TransportationAllowance,
                    Date = salaryUpdateRequest.Date,
                    OvertimeHours = salaryUpdateRequest.OvertimeHours
                };
                var compensation = await _compensationService.UpdateAsync(compensation1, salaryUpdateRequest.OvertimeType);

                Employee employee = await _employeeService.GetAsync(compensation.EmployeeId);
                EmployeeWithCompensationResponse compensationResponse = new()
                {
                    EmployeeId = compensation.EmployeeId,
                    FullName = $"{employee.FirstName} {employee.LastName}",
                    BasePay = compensation.BasePay,
                    SignOnBonus = compensation.SignOnBonus,
                    TransportationAllowance = compensation.TransportationAllowance,
                    Date = compensation.Date,
                    CalculatedSalary = compensation.CalculatedSalary
                };

                return Ok(compensationResponse);

            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(exception.Message);
            }
            catch (Exception exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {exception.Message}");
            }
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(int employeeId, DateTime date)
        {
            Compensation compensation = await _compensationService.GetAsync(employeeId, date);
            if (compensation == null)
                return NotFound();

            int result = await _compensationService.DeleteAsync(compensation.Id);
            if (result == 0)
                return StatusCode(StatusCodes.Status500InternalServerError, "Delete failed.");

            return NoContent();
        }
    }
}