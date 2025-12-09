using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Core.Interfaces.DBContext;
using MISA.Core.Interfaces.Repositories;
using MISA.Core.Utils;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Infrastructure.Repositories
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Lớp repository chung (generic) để thực hiện các thao tác cơ bản với cơ sở dữ liệu.
    ///              Cung cấp các method CRUD (Create, Read, Update, Delete) cho tất cả các entity.
    ///              Sử dụng Dapper để thực thi các câu lệnh SQL và ánh xạ kết quả thành object.
    /// </summary>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly IDBContext _dbContext;
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo BaseRepository với IDBContext
        /// </summary>
        /// <param name="dbContext">Đối tượng IDBContext để quản lý kết nối cơ sở dữ liệu</param>
        public BaseRepository(IDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy kết nối cơ sở dữ liệu từ DBContext
        /// </summary>
        /// <returns>Trả về IDbConnection để sử dụng thực thi câu lệnh SQL</returns>
        protected IDbConnection GetConnection()
        {
            return _dbContext.CreateConnection();
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Thêm một entity mới vào cơ sở dữ liệu
        /// </summary>
        /// <param name="entity">Đối tượng entity cần thêm vào database</param>
        /// <returns>Task hoàn thành sau khi thêm thành công</returns>
        public async Task AddAsync(T entity)
        {
            using var dbConnection = GetConnection();

            var tableName = typeof(T).Name.ToLower();
            var properties = typeof(T).GetProperties();
            var columns = "";
            var columnParam = "";
            var parameters = new DynamicParameters();
            foreach (var prop in properties)
            {
                columns += $"{StringExtenstion.ToSnakeCase(prop.Name)},";
                columnParam += $"@{prop.Name},";
                parameters.Add($"@{prop.Name}", prop.GetValue(entity));
            }

            columns = columns.TrimEnd(',');
            columnParam = columnParam.TrimEnd(',');

            var sqlCommand = $"INSERT INTO {tableName}({columns}) VALUES ({columnParam})";

            var result =await dbConnection.ExecuteAsync(sqlCommand, parameters);
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xóa một entity khỏi cơ sở dữ liệu theo ID
        /// </summary>
        /// <param name="id">ID (Guid) của entity cần xóa</param>
        /// <returns>Task hoàn thành sau khi xóa thành công</returns>
        public async Task DeleteAsync(Guid id)
        {
            using var dbConnection = GetConnection();
            var tableName = typeof(T).Name.ToLower();
            var keyName = $"{tableName}_id";
            var sqlCommand = $"DELETE FROM {tableName} WHERE {keyName} = @id";
            var result = await dbConnection.ExecuteAsync(sqlCommand, new { id });
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy tất cả các entity từ cơ sở dữ liệu
        /// </summary>
        /// <returns>Danh sách tất cả các entity</returns>
        public async Task<List<T>> GetAllAsync()
        {
            using var dbConnection = GetConnection();

            var tableName = typeof(T).Name.ToLower();
            var sqlCommand = $"SELECT * FROM {tableName}";
            var resultx = await dbConnection.QueryAsync(sqlCommand);
            var result = await dbConnection.QueryAsync<T>(sqlCommand);
            return result.ToList();
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy một entity từ cơ sở dữ liệu theo ID
        /// </summary>
        /// <param name="id">ID (Guid) của entity cần lấy</param>
        /// <returns>Entity tìm được hoặc null nếu không tìm thấy</returns>
        public async Task<T> GetByIdAsync(Guid id)
        {
            using var dbConnection = GetConnection();

            var tableName = typeof(T).Name.ToLower();
            var keyName = $"{tableName}_id";
            var sqlCommand = $"SELECT * FROM {tableName} WHERE {keyName} = @id";
            var result = await dbConnection.QueryFirstOrDefaultAsync<T>(sqlCommand, new {id});
            return result;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Cập nhật một entity trong cơ sở dữ liệu
        /// </summary>
        /// <param name="entity">Đối tượng entity chứa dữ liệu cập nhật (phải có ID)</param>
        /// <returns>Task hoàn thành sau khi cập nhật thành công</returns>
        public async Task UpdateAsync(T entity)
        {
            using var dbConnection = GetConnection();

            var tableName = typeof(T).Name.ToLower(); 
            var properties = typeof(T).GetProperties();

            var setClauseSb = new StringBuilder();
            var parameters = new DynamicParameters();

            var keyName = $"{tableName}_id"; 
            object? keyValue = null;

            foreach (var prop in properties)
            {
                var propName = prop.Name; 
                var propValue = prop.GetValue(entity);

                var columnName = StringExtenstion.ToSnakeCase(propName); 
                if (string.Equals(columnName, keyName, StringComparison.OrdinalIgnoreCase))
                {
                    keyValue = propValue;
                    parameters.Add($"@{keyName}", propValue);
                    continue;
                }
                setClauseSb.Append($"{columnName} = @{propName},");
                parameters.Add($"@{propName}", propValue);
            }

            var setClause = setClauseSb.ToString().TrimEnd(',');

            var sqlCommand = $@"
            UPDATE {tableName}
            SET {setClause}
            WHERE {keyName} = @{keyName}
            ";

            await dbConnection.ExecuteAsync(sqlCommand, parameters);
        }
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách các entity từ cơ sở dữ liệu theo các điều kiện lọc
        /// </summary>
        /// <param name="conditions">Đối tượng chứa các điều kiện lọc (các property sẽ được convert thành WHERE clause)</param>
        /// <returns>Danh sách các entity thỏa mãn điều kiện</returns>
        public async Task<List<T>> GetByConditionAsync(object conditions)
        {
            using var dbConnection = GetConnection();

            var tableName = typeof(T).Name.ToLower();
            var conditionProps = conditions.GetType().GetProperties();

            var whereClause = "";
            var parameters = new DynamicParameters();

            foreach (var prop in conditionProps)
            {
                var name = StringExtenstion.ToSnakeCase(prop.Name);
                var value = prop.GetValue(conditions);

                whereClause += $"{name} = @{name} AND ";
                parameters.Add($"@{name}", value);
            }

            whereClause = whereClause.TrimEnd(" AND ".ToCharArray());

            var sql = $@"SELECT * FROM {tableName} {(string.IsNullOrWhiteSpace(whereClause) ? "" : $"WHERE {whereClause}")};";

            var result =  (await dbConnection.QueryAsync<T>(sql, parameters)).ToList();

            return result;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Xóa nhiều entity khỏi cơ sở dữ liệu theo danh sách ID
        /// </summary>
        /// <param name="ids">Danh sách ID (Guid) của các entity cần xóa</param>
        /// <returns>Task hoàn thành sau khi xóa thành công. Sử dụng transaction để đảm bảo tính toàn vẹn dữ liệu</returns>
        public async Task DeleteListAsync(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
                return;

            using var dbConnection = GetConnection();
            dbConnection.Open();

            using var transaction = dbConnection.BeginTransaction();

            try
            {
                var tableName = typeof(T).Name.ToLower();
                var keyName = $"{tableName}_id";

                var sql = $@"DELETE FROM {tableName} WHERE {keyName} IN @Ids";

                await dbConnection.ExecuteAsync(
                    sql,
                    new { Ids = ids },
                    transaction
                );

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

    }
}
