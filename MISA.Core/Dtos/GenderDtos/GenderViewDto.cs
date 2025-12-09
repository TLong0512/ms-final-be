using MISA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Dtos.GenderDtos
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: DTO để trả về thông tin giới tính cho client khi hiển thị.
    ///              Được sử dụng trong các API Get để lấy danh sách giới tính.
    /// </summary>
    public class GenderViewDto
    {
        /// <summary>
        /// ID duy nhất của giới tính
        /// Kiểu dữ liệu: Guid
        /// Chú ý: Sử dụng làm Primary Key
        /// </summary>
        public Guid GenderId { get; set; }

        /// <summary>
        /// Tên giới tính
        /// Kiểu dữ liệu: string
        /// Ví dụ: Nam, Nữ, Khác
        /// </summary>
        public string Name { get; set; }
    }
}
