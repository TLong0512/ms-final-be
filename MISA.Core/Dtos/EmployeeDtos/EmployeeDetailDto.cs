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
    /// Description: DTO để trả về thông tin chi tiết đầy đủ của một nhân viên cho client.
    ///              Được sử dụng trong API GET GetById để lấy toàn bộ thông tin chi tiết nhân viên.
    /// </summary>
    public class EmployeeDetailDto
    {
        public string EmployeeCode { get; set; } = String.Empty;

        /// <summary>
        /// Họ và tên đầy đủ của nhân viên
        /// Kiểu dữ liệu: string
        /// </summary>
        public string Fullname { get; set; } = String.Empty;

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
        /// Ngày cấp căn cước / CMND
        /// Kiểu dữ liệu: DateOnly
        /// </summary>
        public DateOnly? NationalCardProvidedDate { get; set; }

        /// <summary>
        /// Nơi cấp căn cước / CMND
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? NationalCardProvidedPlace { get; set; }

        /// <summary>
        /// Chức vụ nhân viên
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? Position { get; set; }

        /// <summary>
        /// Địa chỉ liên hệ
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Email của nhân viên
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Số điện thoại di động
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Số điện thoại cố định
        /// Kiểu dữ liệu: string
        /// </summary>
        public string? FixedPhoneNumber { get; set; }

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

        /// <summary>
        /// ID giới tính của nhân viên
        /// Kiểu dữ liệu: Guid
        /// Chú ý: FK placeholder
        /// </summary>
        public Guid GenderId { get; set; }

        /// <summary>
        /// ID phòng ban của nhân viên
        /// Kiểu dữ liệu: Guid
        /// Chú ý: FK placeholder
        /// </summary>
        public Guid DepartmentId { get; set; }
    }
}
