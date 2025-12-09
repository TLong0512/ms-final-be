using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MISA.Core.Dtos.EmployeeDtos;
using MISA.Core.Dtos.ExportExcelDto;
using MISA.Core.Interfaces.Services;
using System.Threading.Tasks;

namespace MISA.EmployeeManagementSystem.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeesController(IEmployeeService _employeeService)
        {
            this._employeeService = _employeeService;
        }
        [HttpGet("paging")]
        public async Task<IActionResult> GetEmployeesPaging(int page = 1, int pageSize = 5)
        {
            var response = await _employeeService.GetEmployeesPagingAsync(page, pageSize);
            return Ok(response);
        }
        [HttpGet("filter")]
        public async Task<IActionResult> GeFilteredEmployee(string data,  int page = 1, int pageSize = 5)
        {
            var response = await _employeeService.FilterEmployeesPagingAsync(data, page, pageSize);
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            var response = await _employeeService.GetEmployeeByIdAsync(id);
            return Ok(response);    
        }
        [HttpGet("new-employee-code")]
        public async Task<IActionResult> GetCodeForNewEmployee()
        {
            var response = await _employeeService.GetCodeForEmployee();
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeAddDto employeeAddDto)
        {
            await _employeeService.AddEmployeeAsync(employeeAddDto);
            return Ok("Thêm thành công");
        }
        [HttpPost("export-excel")]
        public async Task<IActionResult> ExportExcel([FromBody] ExportExcelRequestDto request)
        {
            var fileBytes = await _employeeService.ExportToExcelAsync(request);

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"misa-employees.xlsx"
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] EmployeeUpdateDto employeeUpdateDto)
        {
            await _employeeService.UpdateEmployeeAsync(id, employeeUpdateDto);
            return Ok("Sửa thành công");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            await _employeeService.DeleteEmployeeAsync(id);
            return Ok("Xóa thành công");
        }
        [HttpDelete("by-batch")]
        public async Task<IActionResult> DeleteListEmployee([FromBody] List<Guid> employeeIds)
        {
            await _employeeService.DeleteListEmployeeAsync(employeeIds);
            return Ok("Xóa danh sách nhân viên thành công");
        }
    }
}
