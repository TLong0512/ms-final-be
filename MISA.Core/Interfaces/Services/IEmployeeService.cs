using MISA.Core.Dtos.BaseDtos;
using MISA.Core.Dtos.EmployeeDtos;
using MISA.Core.Dtos.ExportExcelDto;
using MISA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<PageResult<EmployeeViewDto>> GetEmployeesPagingAsync(int page, int pageSize);
        Task AddEmployeeAsync(EmployeeAddDto employeeAddDto);
        Task UpdateEmployeeAsync(Guid id, EmployeeUpdateDto employeeUpdateDto);
        Task DeleteEmployeeAsync(Guid id);
        Task<string> GetCodeForEmployee();
        Task<PageResult<EmployeeViewDto>> FilterEmployeesPagingAsync(string data, int page, int pageSize);
        Task<EmployeeDetailDto> GetEmployeeByIdAsync(Guid id);
        Task DeleteListEmployeeAsync(List<Guid> ids);
        Task<byte[]> ExportToExcelAsync(ExportExcelRequestDto request);
    }
}
