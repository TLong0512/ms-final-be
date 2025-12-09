using AutoMapper;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using FluentValidation.Validators;
using MISA.Core.Dtos.BaseDtos;
using MISA.Core.Dtos.EmployeeDtos;
using MISA.Core.Dtos.ExportExcelDto;
using MISA.Core.Entities;
using MISA.Core.Exceptions;
using MISA.Core.Interfaces.Repositories;
using MISA.Core.Interfaces.Services;
using MISA.Core.Mappers;
using MISA.Core.Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Services
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Service dành cho entity Employee, thực hiện các logic nghiệp vụ liên quan đến nhân viên.
    ///              Bao gồm các chức năng: thêm, sửa, xóa, lọc, phân trang, xuất Excel nhân viên.
    ///              Xử lý kiểm tra dữ liệu trùng lặp (mã, email, CCCD, SĐT, ngân hàng) trước khi lưu vào database.
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IGenderRepository _genderRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo EmployeeService
        /// </summary>
        /// <param name="employeeRepository">Repository để truy cập dữ liệu nhân viên</param>
        /// <param name="mapper">AutoMapper để ánh xạ Entity sang DTO</param>
        /// <param name="genderRepository">Repository để truy cập dữ liệu giới tính</param>
        /// <param name="departmentRepository">Repository để truy cập dữ liệu phòng ban</param>
        public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper, IGenderRepository genderRepository, IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _genderRepository = genderRepository;
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Thêm một nhân viên mới vào hệ thống
        /// </summary>
        /// <param name="employeeAddDto">Đối tượng DTO chứa thông tin nhân viên cần thêm</param>
        /// <returns>Task hoàn thành. Throw exception nếu dữ liệu không hợp lệ (trùng mã, email, CCCD, SĐT, etc.)</returns>
        public async Task AddEmployeeAsync(EmployeeAddDto employeeAddDto)
        {
            var employee = _mapper.Map<Employee>(employeeAddDto);
            employee.EmployeeId = Guid.NewGuid();
            employee.CreatedDate = DateTime.Now;
            employee.UpdatedDate = DateTime.Now;
            //TODO: sửa guid người tạo
            employee.CreatedBy = Guid.NewGuid();
            employee.UpdatedBy = Guid.NewGuid();

            // Kiểm tra trùng Mã nhân viên
            var duplicateCodeEmpls = await _employeeRepository.GetByConditionAsync(new { EmployeeCode = employee.EmployeeCode });
            if (duplicateCodeEmpls.Any())
            {
                throw new CustomValidationException(new Dictionary<string, string[]>
                {
                    { "EmployeeCode", new[] { "Mã nhân viên đã tồn tại" } }
                });
            }

            // Kiểm tra trùng CMND/CCCD
            if (!string.IsNullOrEmpty(employee.NationalCardId))
            {
                var duplicateNationalCardEmpls = await _employeeRepository.GetByConditionAsync(new { NationalCardId = employee.NationalCardId });
                if (duplicateNationalCardEmpls.Any())
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "NationalCardId", new[] { "Mã số CCCD/CMND đã tồn tại" } }
                    });
                }
            }

            // Kiểm tra trùng Email
            if (!string.IsNullOrEmpty(employee.Email))
            {
                var duplicateEmailEmpls = await _employeeRepository.GetByConditionAsync(new { Email = employee.Email });
                if (duplicateEmailEmpls.Any())
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "Email", new[] { "Email đã tồn tại" } }
                    });
                }
            }

            // Kiểm tra trùng Số điện thoại di động
            if (!string.IsNullOrEmpty(employee.PhoneNumber))
            {
                var duplicatePhoneEmpls = await _employeeRepository.GetByConditionAsync(new { PhoneNumber = employee.PhoneNumber });
                if (duplicatePhoneEmpls.Any())
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "PhoneNumber", new[] { "Số điện thoại đã tồn tại" } }
                    });
                }
            }

            // Kiểm tra trùng Số điện thoại cố định
            if (!string.IsNullOrEmpty(employee.FixedPhoneNumber))
            {
                var duplicateFixedPhoneEmpls = await _employeeRepository.GetByConditionAsync(new { FixedPhoneNumber = employee.FixedPhoneNumber });
                if (duplicateFixedPhoneEmpls.Any())
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "FixedPhoneNumber", new[] { "Số điện thoại cố định đã tồn tại" } }
                    });
                }
            }
            //throw lỗi không tồn tại mã gender
            var existingGender = await _genderRepository.GetByIdAsync(employee.GenderId);
            if (existingGender == null)
            {
                throw new CustomValidationException(new Dictionary<string, string[]>
                {
                    { "Gender", new[] { "Giới tính không tồn tại" } }
                });
            }
            //throw lỗi không tồn tại mã department
            var existingDepartment = await _departmentRepository.GetByIdAsync(employee.DepartmentId);
            if (existingGender == null)
            {
                throw new CustomValidationException(new Dictionary<string, string[]>
                {
                    { "Department", new[] { "Phòng ban không tồn tại" } }
                });
            }

            // Kiểm tra số tài khoản ngân hàng đã tồn tại trong 1 ngân hàng chưa
            if(!string.IsNullOrEmpty(employee.BankNumber) && !string.IsNullOrEmpty(employee.BankName))
            {
                var duplicateEmplsInABank = await _employeeRepository.GetByConditionAsync(new { BankNumber = employee.BankNumber, BankName = employee.BankName });
                if(duplicateEmplsInABank.Any())
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        {
                            "BankNumber", new[]{$"Số tài khoản  {employee.BankNumber} đã tồn tại tại trong ngân hàng {employee.BankName}"}
                        }
                    });
                }
            }

            await _employeeRepository.AddAsync(employee);
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xóa một nhân viên khỏi hệ thống theo ID
        /// </summary>
        /// <param name="id">ID (Guid) của nhân viên cần xóa</param>
        /// <returns>Task hoàn thành. Throw CustomNotFoundException nếu nhân viên không tồn tại</returns>
        public async Task DeleteEmployeeAsync(Guid id)
        {
            var existingEmployee = _employeeRepository.GetByIdAsync(id);
            if (existingEmployee == null)
            {
                throw new CustomNotFoundException($"Không tìm thấy nhân viên có id là {id}");
            }
            await _employeeRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách nhân viên theo bộ lọc và phân trang
        /// </summary>
        /// <param name="data">Chuỗi tìm kiếm để lọc nhân viên (tìm kiếm trong mã, tên, CCCD, vị trí, email, SĐT, etc.)</param>
        /// <param name="page">Số trang cần lấy (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số bản ghi trên một trang</param>
        /// <returns>PageResult chứa danh sách nhân viên, tổng số nhân viên, số trang, kích thước trang</returns>
        public async Task<PageResult<EmployeeViewDto>> FilterEmployeesPagingAsync(string data, int page, int pageSize)
        {
            //TODO: thêm catch date = null
            var response = await _employeeRepository.FilterEmployeesPagingAsync(data, page, pageSize);
            var result = new List<EmployeeViewDto>();

            foreach (var res in response)
            {
                var resDto = _mapper.Map<EmployeeViewDto>(res);
                var gender = await _genderRepository.GetByIdAsync(res.GenderId);
                var department = await _departmentRepository.GetByIdAsync(res.DepartmentId);
                resDto.Gender = gender.Name;
                resDto.DepartmentName = department.Name;
                result.Add(resDto);
            }
            var totalEmployee = await _employeeRepository.CountAsync(data);
            return new PageResult<EmployeeViewDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalEmployee,
                Items = result
            };
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy mã nhân viên mới dựa trên mã nhân viên gần đây nhất
        /// </summary>
        /// <returns>Chuỗi mã nhân viên tự tăng (ví dụ: từ EMP001 -> EMP002)</returns>
        public async Task<string> GetCodeForEmployee()
        {
            var response = await _employeeRepository.GetLatestEmployeeCode();
            if (response == "")
            {
                throw new CustomNotFoundException($"Không thể tạo mã code cho nhân viên");
            }
            else
            {
                var result = IncrementCode.Increment(response);
                return result;
            }
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy thông tin chi tiết của một nhân viên theo ID
        /// </summary>
        /// <param name="id">ID (Guid) của nhân viên cần lấy</param>
        /// <returns>EmployeeDetailDto chứa toàn bộ thông tin chi tiết nhân viên</returns>
        public async Task<EmployeeDetailDto> GetEmployeeByIdAsync(Guid id)
        {
            var response = await _employeeRepository.GetByIdAsync(id);
            if (response == null)
            {
                throw new CustomNotFoundException($"Không tìm thấy nhân viên có id là {id}");
            }
            else
            {
                var result = _mapper.Map<EmployeeDetailDto>(response);
                return result;
            }
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách tất cả nhân viên với phân trang
        /// </summary>
        /// <param name="page">Số trang cần lấy (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số bản ghi trên một trang</param>
        /// <returns>PageResult chứa danh sách nhân viên, tổng số nhân viên, số trang, kích thước trang</returns>
        public async Task<PageResult<EmployeeViewDto>> GetEmployeesPagingAsync(int page, int pageSize)
        {
            var response = await _employeeRepository.GetEmployeesPagingAsync(page, pageSize);
            var result = new List<EmployeeViewDto>();
            foreach (var res in response)
            {
                var resDto = _mapper.Map<EmployeeViewDto>(res);
                var gender = await _genderRepository.GetByIdAsync(res.GenderId);
                var department = await _departmentRepository.GetByIdAsync(res.DepartmentId);
                resDto.Gender = gender.Name;
                resDto.DepartmentName = department.Name;
                result.Add(resDto);
            }
            var totalEmployee = await _employeeRepository.CountAsync();
            return new PageResult<EmployeeViewDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalEmployee,
                Items = result
            };
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Cập nhật thông tin nhân viên
        /// </summary>
        /// <param name="id">ID (Guid) của nhân viên cần cập nhật</param>
        /// <param name="employeeUpdateDto">Đối tượng DTO chứa thông tin nhân viên cần cập nhật</param>
        /// <returns>Task hoàn thành. Throw exception nếu dữ liệu không hợp lệ hoặc nhân viên không tồn tại</returns>
        public async Task UpdateEmployeeAsync(Guid id, EmployeeUpdateDto employeeUpdateDto)
        {
            var existingEmployee = await _employeeRepository.GetByIdAsync(id);
            if (existingEmployee == null)
            {
                throw new CustomNotFoundException($"Không tìm thấy nhân viên có id là {id}");
            }
            else
            {
                var updatedEmployee = _mapper.Map<Employee>(employeeUpdateDto);

                // Kiểm tra trùng Mã nhân viên
                var duplicateCodeEmpls = await _employeeRepository.GetByConditionAsync(new { EmployeeCode = updatedEmployee.EmployeeCode });
                if (duplicateCodeEmpls.Any() && duplicateCodeEmpls.Any(x => x.EmployeeId != existingEmployee.EmployeeId))
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "EmployeeCode", new[] { "Mã nhân viên đã tồn tại" } }
                    });
                }

                // Kiểm tra trùng CMND/CCCD
                if (!string.IsNullOrEmpty(updatedEmployee.NationalCardId))
                {
                    var duplicateNationalCardEmpls = await _employeeRepository.GetByConditionAsync(new { NationalCardId = updatedEmployee.NationalCardId });
                    if (duplicateNationalCardEmpls.Any() && duplicateNationalCardEmpls.Any(x => x.NationalCardId != existingEmployee.NationalCardId))
                    {
                        throw new CustomValidationException(new Dictionary<string, string[]>
                        {
                            { "NationalCardId", new[] { "Mã số CCCD/CMND đã tồn tại" } }
                        });
                    }
                }

                // Kiểm tra trùng Email
                if (!string.IsNullOrEmpty(updatedEmployee.Email))
                {
                    var duplicateEmailEmpls = await _employeeRepository.GetByConditionAsync(new { Email = updatedEmployee.Email });
                    if (duplicateEmailEmpls.Any() && duplicateEmailEmpls.Any(x => x.Email != existingEmployee.Email))
                    {
                        throw new CustomValidationException(new Dictionary<string, string[]>
                        {
                            { "Email", new[] { "Email đã tồn tại" } }
                        });
                    }
                }

                // Kiểm tra trùng Số điện thoại di động
                if (!string.IsNullOrEmpty(updatedEmployee.PhoneNumber))
                {
                    var duplicatePhoneEmpls = await _employeeRepository.GetByConditionAsync(new { PhoneNumber = updatedEmployee.PhoneNumber });
                    if (duplicatePhoneEmpls.Any() && duplicatePhoneEmpls.Any(x => x.PhoneNumber != existingEmployee.PhoneNumber))
                    {
                        throw new CustomValidationException(new Dictionary<string, string[]>
                        {
                            { "PhoneNumber", new[] { "Số điện thoại đã tồn tại" } }
                        });
                    }
                }

                // Kiểm tra trùng Số điện thoại cố định
                if (!string.IsNullOrEmpty(updatedEmployee.FixedPhoneNumber))
                {
                    var duplicateFixedPhoneEmpls = await _employeeRepository.GetByConditionAsync(new { FixedPhoneNumber = updatedEmployee.FixedPhoneNumber });
                    if (duplicateFixedPhoneEmpls.Any() && duplicateFixedPhoneEmpls.Any(x => x.FixedPhoneNumber != existingEmployee.FixedPhoneNumber))
                    {
                        throw new CustomValidationException(new Dictionary<string, string[]>
                        {
                            { "FixedPhoneNumber", new[] { "Số điện thoại cố định đã tồn tại" } }
                        });
                    }
                }
                //throw lỗi không tồn tại mã gender
                var existingGender = await _genderRepository.GetByIdAsync(updatedEmployee.GenderId);
                if (existingGender == null)
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "Gender", new[] { "Giới tính không tồn tại" } }
                    });
                }
                //throw lỗi không tồn tại mã department
                var existingDepartment = await _departmentRepository.GetByIdAsync(updatedEmployee.DepartmentId);
                if (existingGender == null)
                {
                    throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        { "Department", new[] { "Phòng ban không tồn tại" } }
                    });
                }
                // Kiểm tra số tài khoản ngân hàng đã tồn tại trong 1 ngân hàng chưa
                if (!string.IsNullOrEmpty(updatedEmployee.BankNumber) && !string.IsNullOrEmpty(updatedEmployee.BankName))
                {
                    var duplicateEmplsInABank = await _employeeRepository.GetByConditionAsync(new { BankNumber = updatedEmployee.BankNumber, BankName = updatedEmployee.BankName });
                    if (duplicateEmplsInABank.Any() && duplicateEmplsInABank.Any(x=> x.BankNumber != existingEmployee.BankNumber || x.BankName != existingEmployee.BankName))
                    {
                        throw new CustomValidationException(new Dictionary<string, string[]>
                    {
                        {
                            "BankNumber", new[]{$"Số tài khoản  {updatedEmployee.BankNumber} đã tồn tại tại trong ngân hàng {updatedEmployee.BankName}"}
                        }
                    });
                    }
                }

                updatedEmployee.EmployeeId = id;
                updatedEmployee.CreatedDate = existingEmployee.CreatedDate;
                updatedEmployee.CreatedBy = existingEmployee.CreatedBy;
                //TODO: update update by theo session
                updatedEmployee.UpdatedBy = Guid.NewGuid();
                updatedEmployee.UpdatedDate = DateTime.Now;

                await _employeeRepository.UpdateAsync(updatedEmployee);
            }
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xuất danh sách nhân viên ra file Excel
        /// </summary>
        /// <param name="request">Đối tượng ExportExcelRequestDto chứa thông tin về các cột cần xuất và cách định dạng</param>
        /// <returns>Mảng byte chứa dữ liệu file Excel (*.xlsx)</returns>
        public async Task<byte[]> ExportToExcelAsync(ExportExcelRequestDto request)
        {
            var employees = await _employeeRepository.GetAllAsync();
            var data = new List<EmployeeViewDto>();
            foreach(var empl in employees)
            {
                var emplDto = _mapper.Map<EmployeeViewDto>(empl);
                var gender = await _genderRepository.GetByIdAsync(empl.GenderId);
                var department = await _departmentRepository.GetByIdAsync(empl.DepartmentId);
                emplDto.Gender = gender.Name;
                emplDto.DepartmentName = department.Name;
                data.Add(emplDto);
            }

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Danh sách nhân viên");

            var columns = request.Columns;

            for (int i = 0; i < columns.Count; i++)
            {
                ws.Cell(1, i + 1).Value = columns[i].Label;
            }

            var headerRange = ws.Range(1, 1, 1, columns.Count);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            int row = 2;
            foreach (var item in data)
            {
                var type = item.GetType();

                for (int col = 0; col < columns.Count; col++)
                {
                    string key = StringExtenstion.ToPascalCase(columns[col].Key);

                    var prop = type.GetProperty(key);
                    var value = prop?.GetValue(item);

                    if (value is DateOnly dateOnly)
                    {
                        ws.Cell(row, col + 1).Value = dateOnly.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ws.Cell(row, col + 1).Value = value?.ToString();
                    }
                }

                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xóa nhiều nhân viên cùng lúc theo danh sách ID
        /// </summary>
        /// <param name="ids">Danh sách ID (Guid) của các nhân viên cần xóa</param>
        /// <returns>Task hoàn thành. Throw CustomApiException nếu có lỗi xảy ra trong quá trình xóa</returns>
        public async Task DeleteListEmployeeAsync(List<Guid> ids)
        {
            try
            {
                await _employeeRepository.DeleteListAsync(ids);
            }
            catch
            {
                throw new CustomApiExeption("Lỗi xảy ra trong quá trình xóa danh sách nhân viên"); 
            }
        }
    }
}
