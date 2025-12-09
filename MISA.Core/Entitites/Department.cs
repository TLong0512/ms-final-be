using System;

namespace MISA.Core.Entities
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 30-11-2025
    /// Last Update Date: 
    /// Description: Entity Department đại diện cho phòng ban trong công ty.
    ///              Bao gồm ID phòng ban và tên phòng ban.
    /// </summary>
    public class Department : BaseEntity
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
