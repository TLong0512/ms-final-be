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
    /// Description: Repository dành cho entity Gender, kế thừa từ BaseRepository.
    ///              Cung cấp các method CRUD cơ bản để quản lý thông tin giới tính.
    /// </summary>
    public class GenderRepository : BaseRepository<Gender>, IGenderRepository
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo GenderRepository
        /// </summary>
        /// <param name="dbContext">Đối tượng IDBContext để quản lý kết nối cơ sở dữ liệu</param>
        public GenderRepository(IDBContext dbContext) : base(dbContext)
        {
        }
    }
}
