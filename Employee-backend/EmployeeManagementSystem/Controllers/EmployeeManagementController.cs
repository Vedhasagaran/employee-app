using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Service.DTO;
using EmployeeManagementSystem.Service.Interface;

namespace EmployeeManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeManagementController : ControllerBase
    {
        private readonly IEmployeeManagementService _employeeManagementService;
        public EmployeeManagementController(IEmployeeManagementService employeeManagementService)
        {
            _employeeManagementService = employeeManagementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var result = await _employeeManagementService.GetAllEmployees();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            var result = await _employeeManagementService.GetEmployeeById(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(EmployeeDTO employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _employeeManagementService.AddEmployee(employee);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(EmployeeDTO employee)
        {
            var result = await _employeeManagementService.UpdateEmployee(employee);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            await _employeeManagementService.DeleteEmployee(id);
            return Ok();
        }

    }
}
