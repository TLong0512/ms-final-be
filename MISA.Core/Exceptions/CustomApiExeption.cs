using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Exceptions
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Lớp exception cơ bản cho API, cung cấp thông tin lỗi với StatusCode và ErrorCode.
    ///              Được sử dụng để ném các exception có status code và error code tùy chỉnh từ API.
    /// </summary>
    public class CustomApiExeption : Exception
    {
        /// <summary>
        /// Mã HTTP Status Code của lỗi (mặc định: 500)
        /// </summary>
        public int StatusCode { get; }
        
        /// <summary>
        /// Mã lỗi tùy chỉnh để định danh loại lỗi (mặc định: "ERROR")
        /// </summary>
        public string ErrorCode { get; }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo CustomApiExeption
        /// </summary>
        /// <param name="message">Thông báo lỗi chi tiết</param>
        /// <param name="errorCode">Mã lỗi tùy chỉnh (mặc định: "ERROR")</param>
        /// <param name="statusCode">Mã HTTP status code (mặc định: 500)</param>
        public CustomApiExeption(
            string message,
            string errorCode = "ERROR",
            int statusCode = 500)
            : base(message)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
        }
    }
}
