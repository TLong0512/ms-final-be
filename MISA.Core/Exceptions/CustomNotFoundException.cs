using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Exceptions
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Exception được ném khi tài nguyên không được tìm thấy (404 Not Found).
    ///              Kế thừa từ CustomApiExeption với status code cố định là 404.
    /// </summary>
    public class CustomNotFoundException : CustomApiExeption
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo CustomNotFoundException
        /// </summary>
        /// <param name="message">Thông báo lỗi chi tiết (ví dụ: "Không tìm thấy nhân viên có id là xxx")</param>
        public CustomNotFoundException(string message) : base(message, "NOT_FOUND", StatusCodes.Status404NotFound)
        {
        }
    }
}
