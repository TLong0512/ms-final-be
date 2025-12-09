using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Dtos.DepartmentDtos
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: DTO để trả về thông tin phòng ban cho client khi hiển thị.
    ///              Được sử dụng trong các API Get để lấy danh sách phòng ban.
    /// </summary>
    public class DepartmentViewDto
    {
        /// <summary>
        /// ID duy nhất của phòng ban
        /// Kiểu dữ liệu: Guid
        /// Chú ý: Sử dụng làm Primary Key
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Tên phòng ban
        /// Kiểu dữ liệu: string
        /// Chú ý: Mỗi phòng ban nên có tên duy nhất
        /// </summary>
        public string Name { get; set; }
    }
}
