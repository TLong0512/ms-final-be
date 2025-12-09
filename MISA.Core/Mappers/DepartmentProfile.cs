using AutoMapper;
using MISA.Core.Dtos.DepartmentDtos;
using MISA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Mappers
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Profile AutoMapper cho entity Department và DTO tương ứng.
    ///              Định cấu hình ánh xạ hai chiều giữa Department và DepartmentViewDto.
    /// </summary>
    public class DepartmentProfile: Profile
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo và cấu hình ánh xạ
        /// </summary>
        public DepartmentProfile()
        {
            // Ánh xạ hai chiều giữa Department entity và DepartmentViewDto
            CreateMap<Department, DepartmentViewDto>().ReverseMap();
        }
    }
}
