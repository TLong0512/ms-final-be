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
    /// Description: Repository dành cho entity Department, kế thừa từ BaseRepository.
    ///              Cung cấp các method CRUD cơ bản để quản lý thông tin phòng ban.
    /// </summary>
    public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo DepartmentRepository
        /// </summary>
        /// <param name="dbContext">Đối tượng IDBContext để quản lý kết nối cơ sở dữ liệu</param>
        public DepartmentRepository(IDBContext dbContext) : base(dbContext)
        {
        }
    }
}
