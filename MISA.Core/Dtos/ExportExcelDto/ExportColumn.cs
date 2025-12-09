using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Dtos.ExportExcelDto
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: DTO để định nghĩa một cột trong file Excel được xuất.
    ///              Chứa Key (tên property) và Label (tên hiển thị trên header Excel).
    /// </summary>
    public class ExportColumn
    {
        /// <summary>
        /// Tên property của EmployeeViewDto cần lấy dữ liệu
        /// Ví dụ: "EmployeeCode", "FullName", "Gender", etc.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Tên hiển thị của cột trong file Excel (header)
        /// Ví dụ: "Mã nhân viên", "Họ tên", "Giới tính", etc.
        /// </summary>
        public string Label { get; set; } = string.Empty;
    }
}
