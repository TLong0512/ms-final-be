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
    /// Description: DTO để nhận yêu cầu từ client khi xuất danh sách nhân viên ra file Excel.
    ///              Chứa danh sách các cột cần xuất với tên hiển thị tương ứng.
    /// </summary>
    public class ExportExcelRequestDto
    {
        /// <summary>
        /// Danh sách các cột cần xuất ra file Excel
        /// Mỗi ExportColumn chứa Key (tên property) và Label (tên hiển thị)
        /// </summary>
        public List<ExportColumn> Columns { get; set; } = new();
    }
}
