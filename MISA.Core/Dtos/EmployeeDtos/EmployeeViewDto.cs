using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Dtos.EmployeeDtos
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: DTO để trả về thông tin tóm tắt nhân viên cho client khi hiển thị danh sách.
    ///              Được sử dụng trong các API Get (GetAll, Paging, Filter) để trả về danh sách nhân viên.
    ///              Chứa các thông tin chính: mã, tên, giới tính, phòng ban, CCCD, vị trí, ngân hàng.
    /// </summary>
    public class EmployeeViewDto
    {
        public Guid EmployeeId { get; set; }

        /// <summary>
        /// Mã nhân viên
        /// Kiểu dữ liệu: string
        /// Ví dụ: EMP001, EMP002
        /// </summary>
        public string EmployeeCode { get; set; } = String.Empty;

        public string Gender { get; set; } = String.Empty;

        public string DepartmentName { get; set; } = String.Empty;

        /// <summary>
        /// Họ và tên đầy đủ của nhân viên
        /// Kiểu dữ liệu: string
        /// </summary>
        public string FullName { get; set; } = String.Empty;

        /// <summary>
        /// Ngày sinh của nhân viên
        /// Kiểu dữ liệu: DateOnly
        /// </summary>
        public DateOnly? DateOfBirth { get; set; }

        /// <summary>
        /// Số chứng minh nhân dân / căn cước công dân
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? NationalCardId { get; set; }

        /// <summary>
        /// Chức vụ nhân viên
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? Position { get; set; }

        /// <summary>
        /// Số tài khoản ngân hàng
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? BankNumber { get; set; }

        /// <summary>
        /// Tên ngân hàng
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? BankName { get; set; }

        /// <summary>
        /// Chi nhánh ngân hàng
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? BankBranch { get; set; }
    }
}
