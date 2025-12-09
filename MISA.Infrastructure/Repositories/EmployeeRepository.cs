using Dapper;
using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.Core.Entities;
using MISA.Core.Interfaces.DBContext;
using MISA.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Infrastructure.Repositories
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Repository dành cho entity Employee, kế thừa từ BaseRepository.
    ///              Cung cấp các method CRUD cơ bản và các method tùy chỉnh để quản lý thông tin nhân viên.
    ///              Bao gồm các chức năng lọc, phân trang, đếm nhân viên và lấy mã nhân viên mới nhất.
    /// </summary>
    public class EmployeeRepository : BaseRepository<Employee>, IEmployeeRepository
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo EmployeeRepository
        /// </summary>
        /// <param name="dbContext">Đối tượng IDBContext để quản lý kết nối cơ sở dữ liệu</param>
        public EmployeeRepository(IDBContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Đếm tổng số nhân viên trong cơ sở dữ liệu
        /// </summary>
        /// <param name="data">Chuỗi tìm kiếm để lọc nhân viên (tìm kiếm trong mã, tên, CCCD, vị trí, etc.). Nếu null sẽ đếm tất cả</param>
        /// <returns>Số lượng nhân viên thỏa mãn điều kiện</returns>
        public async Task<int> CountAsync(string? data = null)
        {
            using var dbConnection = GetConnection();
            var sqlCount = "";
            var count = 0;
            if (data == null)
            {
                sqlCount = "SELECT COUNT(*) FROM employee";
                count = await dbConnection.ExecuteScalarAsync<int>(sqlCount);
            }
            else
            {
                sqlCount = @"
                    SELECT COUNT(*)
                    FROM employee
                    WHERE
                        employee_code LIKE CONCAT('%', @data, '%')
                        OR LOWER(fullname) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(national_card_id) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(national_card_provided_place) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(position) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(address) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(email) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(phone_number) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(fixed_phone_number) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(bank_number) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(bank_name) LIKE CONCAT('%', LOWER(@data), '%')
                        OR LOWER(bank_branch) LIKE CONCAT('%', LOWER(@data), '%')";
                count = await dbConnection.ExecuteScalarAsync<int>(sqlCount, new { data = data });
            } 
            return count;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy mã nhân viên mới nhất (được tạo gần đây nhất) từ cơ sở dữ liệu
        /// </summary>
        /// <returns>Mã nhân viên (employee_code) mới nhất hoặc chuỗi rỗng nếu không tìm thấy</returns>
        public async Task<string> GetLatestEmployeeCode()
        {
            using var dbConnection = GetConnection();
            var sqlCommand = "SELECT employee_code FROM employee ORDER BY created_date DESC LIMIT 1";
            var result = await dbConnection.ExecuteScalarAsync<string>(sqlCommand) ?? "";
            return result;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách nhân viên với phân trang
        /// </summary>
        /// <param name="page">Số trang cần lấy (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số bản ghi trên một trang</param>
        /// <returns>Danh sách nhân viên theo trang yêu cầu, sắp xếp giảm dần theo ngày tạo</returns>
        public async Task<List<Employee>> GetEmployeesPagingAsync(int page, int pageSize)
        {
            using var dbConnection = GetConnection();
            var sqlPaging = "SELECT * FROM employee ORDER BY created_date DESC LIMIT @pageSize OFFSET @offset ";
            var response = await dbConnection.QueryAsync<Employee>(sqlPaging, new { pageSize = pageSize, offset = (page - 1) * pageSize });
            return response.ToList();
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách nhân viên với bộ lọc và phân trang
        /// </summary>
        /// <param name="data">Chuỗi tìm kiếm để lọc nhân viên (tìm kiếm trong mã, tên, CCCD, vị trí, địa chỉ, email, điện thoại, etc.)</param>
        /// <param name="page">Số trang cần lấy (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số bản ghi trên một trang</param>
        /// <returns>Danh sách nhân viên thỏa mãn điều kiện lọc, theo trang yêu cầu, sắp xếp giảm dần theo ngày tạo</returns>
        public async Task<List<Employee>> FilterEmployeesPagingAsync(string data, int page, int pageSize)
        {
            using var dbConnection = GetConnection();

            var sqlCommand = @"
                SELECT *
                FROM employee
                WHERE
                    employee_code LIKE CONCAT('%', @data, '%')
                    OR LOWER(fullname) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(national_card_id) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(national_card_provided_place) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(position) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(address) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(email) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(phone_number) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(fixed_phone_number) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(bank_number) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(bank_name) LIKE CONCAT('%', LOWER(@data), '%')
                    OR LOWER(bank_branch) LIKE CONCAT('%', LOWER(@data), '%')
                ORDER BY created_date DESC
                LIMIT @pageSize OFFSET @offset;
            ";
            var respnose = await dbConnection.QueryAsync<Employee>(sqlCommand, new { data = data, pageSize = pageSize, offset = (page-1) * pageSize });
            return respnose.ToList();
        }
    }
}
