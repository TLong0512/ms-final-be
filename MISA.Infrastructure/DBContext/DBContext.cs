using Microsoft.Extensions.Configuration;
using MISA.Core.Interfaces.DBContext;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Infrastructure.DBContext
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Lớp quản lý kết nối cơ sở dữ liệu MySQL.
    ///              Triển khai interface IDBContext, cung cấp phương thức tạo kết nối MySQL.
    ///              Lấy connection string từ configuration (appsettings.json).
    /// </summary>
    public class DBContext : IDBContext
    {
        private readonly string _connectionString;
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo DBContext
        /// </summary>
        /// <param name="configuration">IConfiguration để lấy connection string từ appsettings</param>
        public DBContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Tạo một kết nối mới tới database MySQL
        /// </summary>
        /// <returns>IDbConnection - kết nối MySQL mới (chưa mở)</returns>
        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
