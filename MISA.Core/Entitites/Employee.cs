using System;

namespace MISA.Core.Entities
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 30-11-2025
    /// Last Update Date: 
    /// Description: Entity Employee đại diện cho nhân viên trong công ty.
    ///              Bao gồm các thông tin cơ bản, thông tin liên quan đến CCCD, thông tin liên hệ, ngân hàng
    ///              và tham chiếu đến giới tính và phòng ban.
    /// </summary>
    public class Employee : BaseEntity
    {
        /// <summary>
        /// ID duy nhất của nhân viên
        /// Kiểu dữ liệu: Guid
        /// Chú ý: Sử dụng làm Primary Key
        /// </summary>
        public Guid EmployeeId { get; set; }

        /// <summary>
        /// Mã nhân viên
        /// Kiểu dữ liệu: string
        /// Ví dụ: EMP001, EMP002
        /// </summary>
        public string EmployeeCode { get; set; }

        /// <summary>
        /// Họ và tên đầy đủ của nhân viên
        /// Kiểu dữ liệu: string
        /// </summary>
        public string Fullname { get; set; }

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
        //public Gender Gender { get; set; }

        /// <summary>
        /// ID phòng ban của nhân viên
        /// Kiểu dữ liệu: Guid
        /// Chú ý: FK placeholder
        /// </summary>
        public Guid DepartmentId { get; set; }
        //public Department Department { get; set; }
    }
}
