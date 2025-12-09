using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Dtos.BaseDtos
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: DTO để trả về dữ liệu phân trang cho client.
    ///              Bao gồm thông tin số trang, kích thước trang, tổng số item, danh sách item và tính toán tổng số trang.
    /// </summary>
    public class PageResult<T>
    {
        /// <summary>
        /// Số trang hiện tại (bắt đầu từ 1)
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// Số lượng item trên một trang
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Tổng số item có trong database (không phải trên một trang)
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// Tổng số trang (được tính toán dựa trên TotalItems và PageSize)
        /// </summary>
        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);

        /// <summary>
        /// Danh sách các item trên trang hiện tại
        /// </summary>
        public List<T> Items { get; set; }
    }
}
