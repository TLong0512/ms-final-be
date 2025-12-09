using System;

namespace MISA.Core.Entities
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 30-11-2025
    /// Last Update Date: 
    /// Description: Entity Gender đại diện cho giới tính của nhân viên.
    ///              Bao gồm ID giới tính và tên giới tính.
    /// </summary>
    public class Gender : BaseEntity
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
