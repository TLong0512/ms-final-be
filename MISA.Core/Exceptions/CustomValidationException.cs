using FluentValidation.Results;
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
    /// Description: Exception được ném khi dữ liệu validation thất bại (400 Bad Request).
    ///              Chứa dictionary các lỗi validation cho từng trường dữ liệu.
    ///              Kế thừa từ CustomApiExeption với status code cố định là 400.
    /// </summary>
    public class CustomValidationException : CustomApiExeption
    {
        /// <summary>
        /// Dictionary chứa lỗi validation theo trường dữ liệu
        /// Key: Tên property, Value: Mảng thông báo lỗi
        /// </summary>
        public IDictionary<string, string[]> Errors { get; }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo từ danh sách ValidationFailure từ FluentValidation
        /// </summary>
        /// <param name="failures">Danh sách ValidationFailure từ FluentValidation</param>
        public CustomValidationException(IEnumerable<ValidationFailure> failures)
            : base("Validation failed", "VALIDATION_ERROR", StatusCodes.Status400BadRequest)
        {
            Errors = failures
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ErrorMessage).ToArray()
                );
        }
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo từ dictionary lỗi
        /// </summary>
        /// <param name="errors">Dictionary chứa lỗi validation (Key: property name, Value: mảng thông báo lỗi)</param>
        public CustomValidationException(IDictionary<string, string[]> errors)
            : base("Validation failed", "VALIDATION_ERROR", StatusCodes.Status400BadRequest)
        {
            Errors = errors;
        }
    }
}
