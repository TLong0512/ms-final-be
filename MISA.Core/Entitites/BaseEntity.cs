using System;

namespace MISA.Core.Entities
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Description: Lớp cơ sở BaseEntity chứa các trường chung cho tất cả các entity trong hệ thống.
    ///              Bao gồm các thông tin audit như ngày tạo, người tạo, ngày cập nhật cuối cùng và người cập nhật.
    ///              Các lớp entity khác sẽ kế thừa từ lớp này để sử dụng các tính năng audit tự động.
    /// </summary>
    public class BaseEntity
    {
        /// <summary>
        /// Ngày tạo bản ghi
        /// Kiểu dữ liệu: DateTime
        /// Mô tả: Lưu lại thời điểm bản ghi được tạo lần đầu tiên trong cơ sở dữ liệu.
        ///        Được thiết lập tự động khi bản ghi mới được tạo.
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// ID người tạo bản ghi
        /// Kiểu dữ liệu: Guid
        /// Mô tả: Lưu ID (thường là ID user) của người tạo ra bản ghi này.
        ///        Được sử dụng để theo dõi người dùng nào đã tạo bản ghi.
        /// </summary>
        public Guid CreatedBy { get; set; }

        /// <summary>
        /// Ngày cập nhật bản ghi gần nhất
        /// Kiểu dữ liệu: DateTime
        /// Mô tả: Lưu lại thời điểm bản ghi được cập nhật lần cuối cùng.
        ///        Được cập nhật tự động mỗi khi bản ghi có thay đổi.
        ///        Nếu bản ghi chưa bao giờ được cập nhật, giá trị này có thể bằng CreatedDate.
        /// </summary>
        public DateTime UpdatedDate { get; set; }

        /// <summary>
        /// ID người cập nhật bản ghi gần nhất
        /// Kiểu dữ liệu: Guid
        /// Mô tả: Lưu ID (thường là ID user) của người cập nhật bản ghi lần cuối cùng.
        ///        Được sử dụng để theo dõi người dùng nào đã thực hiện cập nhật gần đây nhất.
        ///        Nếu bản ghi chưa bao giờ được cập nhật, giá trị này có thể bằng CreatedBy.
        /// </summary>
        public Guid UpdatedBy { get; set; }
    }
}
