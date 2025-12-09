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
    /// Description: Lớp tiện ích để tự động tăng mã (code) theo định dạng prefix + số.
    ///              Ví dụ: EMP001 -> EMP002, NV100 -> NV101.
    ///              Được sử dụng để tạo mã nhân viên mới tự động.
    /// </summary>
    public static class IncrementCode
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Tăng mã code lên 1 đơn vị
        /// </summary>
        /// <param name="code">Mã hiện tại cần tăng (ví dụ: "EMP001", "NV100")</param>
        /// <param name="maxSize">Độ dài tối đa của code kết quả (mặc định: 25). Throw exception nếu vượt quá</param>
        /// <returns>Mã mới sau khi tăng (ví dụ: "EMP002", "NV101")</returns>
        /// <exception cref="ArgumentException">Khi code null/rỗng hoặc phần số không hợp lệ</exception>
        /// <exception cref="InvalidOperationException">Khi code mới vượt quá độ dài tối đa</exception>
        public static string Increment(string code, int maxSize = 25)
        {
            if (string.IsNullOrEmpty(code))
                //TODO custom exception
                throw new ArgumentException("Code không được null hoặc rỗng.");

            // Tìm vị trí bắt đầu của phần số trong code
            int i = 0;
            while (i < code.Length && !char.IsDigit(code[i]))
            {
                i++;
            }

            // Tách phần prefix (ký tự) và phần số
            string prefix = code.Substring(0, i);
            string numberPart = code.Substring(i);

            // Parse phần số và tăng lên 1
            int number = 0;
            if (!string.IsNullOrEmpty(numberPart))
            {
                if (!int.TryParse(numberPart, out number))
                    //TODO custom exception
                    throw new ArgumentException("Phần số không hợp lệ.");
            }

            number += 1;

            // Định dạng phần số mới với padding (tối thiểu 4 ký tự)
            string newNumberPart = number.ToString();
            if (newNumberPart.Length < 4)
                newNumberPart = newNumberPart.PadLeft(4, '0');

            // Kết hợp prefix với phần số mới
            string newCode = prefix + newNumberPart;

            // Kiểm tra độ dài tối đa
            if (newCode.Length > maxSize)
                //TODO custom exception
                throw new InvalidOperationException($"Tổng độ dài code vượt quá {maxSize} ký tự.");

            return newCode;
        }

    }
}
