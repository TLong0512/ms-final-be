using AutoMapper;
using MISA.Core.Dtos.GenderDtos;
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
    /// Description: Profile AutoMapper cho entity Gender và DTO tương ứng.
    ///              Định cấu hình ánh xạ hai chiều giữa Gender và GenderViewDto.
    /// </summary>
    public class GenderProfile: Profile
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo và cấu hình ánh xạ
        /// </summary>
        public GenderProfile()
        {
            // Ánh xạ hai chiều giữa Gender entity và GenderViewDto
            CreateMap<Gender, GenderViewDto>().ReverseMap();
        }
    }
}
