using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Utils
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Lớp tiện ích chứa các phương thức mở rộng (extension methods) cho string.
    ///              Cung cấp các hàm chuyển đổi format: PascalCase, camelCase, snake_case.
    /// </summary>
    public static class StringExtenstion
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Chuyển đổi string từ camelCase sang PascalCase (viết hoa ký tự đầu tiên)
        /// </summary>
        /// <param name="camelCase">Chuỗi cần chuyển đổi (ví dụ: "employeeCode")</param>
        /// <returns>Chuỗi đã chuyển đổi (ví dụ: "EmployeeCode")</returns>
        public static string ToPascalCase(string camelCase)
        {
            if (string.IsNullOrEmpty(camelCase))
                return camelCase;

            if (camelCase.Length == 1)
                return camelCase.ToUpper();

            return char.ToUpper(camelCase[0]) + camelCase.Substring(1);
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Chuyển đổi string từ PascalCase/camelCase sang snake_case
        /// </summary>
        /// <param name="input">Chuỗi cần chuyển đổi (ví dụ: "EmployeeCode")</param>
        /// <returns>Chuỗi đã chuyển đổi (ví dụ: "employee_code")</returns>
        public static string ToSnakeCase(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                var c = input[i];
                // Nếu là ký tự viết hoa, thêm dấu gạch dưới trước nó (trừ ký tự đầu tiên)
                if (char.IsUpper(c))
                {
                    if (i > 0)
                        sb.Append('_');
                    // Chuyển thành chữ thường
                    sb.Append(char.ToLower(c));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}
