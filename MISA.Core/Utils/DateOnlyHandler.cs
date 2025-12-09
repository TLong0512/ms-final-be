using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Utils
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: TypeHandler tùy chỉnh cho Dapper để xử lý kiểu DateOnly từ .NET 6+.
    ///              Dapper không hỗ trợ trực tiếp DateOnly nên cần custom handler để chuyển đổi giữa DateOnly và DateTime.
    /// </summary>
    public class DateOnlyHandler: SqlMapper.TypeHandler<DateOnly>
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Parse giá trị từ database (DateTime) sang DateOnly
        /// </summary>
        /// <param name="value">Giá trị từ database (kiểu DateTime)</param>
        /// <returns>Giá trị DateOnly tương ứng</returns>
        public override DateOnly Parse(object value)
       => DateOnly.FromDateTime((DateTime)value);

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Gán giá trị DateOnly vào parameter của câu lệnh SQL
        /// </summary>
        /// <param name="parameter">IDbDataParameter của câu lệnh SQL</param>
        /// <param name="value">Giá trị DateOnly cần gán</param>
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
            => parameter.Value = value.ToDateTime(TimeOnly.MinValue);
    }
}
