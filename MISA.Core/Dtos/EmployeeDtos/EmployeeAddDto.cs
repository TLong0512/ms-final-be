using MISA.Core.Entities;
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
    /// Description: DTO để nhận dữ liệu từ client khi thêm nhân viên mới.
    ///              Được sử dụng trong API POST create nhân viên, không chứa EmployeeId (tự tạo).
    /// </summary>
    public class EmployeeAddDto
    {
        public string EmployeeCode { get; set; } = string.Empty; // required
        public string FullName { get; set; } = string.Empty;      // required
        public DateOnly? DateOfBirth { get; set; }               // optional
        public string? NationalCardId { get; set; }             // optional
        public DateOnly? NationalCardProvidedDate { get; set; } // optional
        public string? NationalCardProvidedPlace { get; set; }  // optional
        public string? Position { get; set; }                   // optional
        public string? Address { get; set; }                    // optional
        public string? Email { get; set; }                      // optional
        public string? PhoneNumber { get; set; }                // optional
        public string? FixedPhoneNumber { get; set; }           // optional
        public string? BankNumber { get; set; }                 // optional
        public string? BankName { get; set; }                   // optional
        public string? BankBranch { get; set; }                 // optional
        public Guid GenderId { get; set; }                      // required
        public Guid DepartmentId { get; set; }
    }
}
