using AutoMapper;
using MISA.Core.Dtos.GenderDtos;
using MISA.Core.Entities;
using MISA.Core.Interfaces.Repositories;
using MISA.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Services
{
    /// <summary>
    /// Created By: Nguyễn Thanh Long
    /// Created Date: 09-12-2025
    /// Last Update Date: 
    /// Description: Service dành cho entity Gender, thực hiện các logic nghiệp vụ liên quan đến giới tính.
    ///              Kết nối giữa Controller và Repository, xử lý dữ liệu và ánh xạ sang DTO.
    /// </summary>
    public class GenderService : IGenderService
    {
        private readonly IGenderRepository _genderRepository;
        private readonly IMapper _mapper;
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo GenderService
        /// </summary>
        /// <param name="genderRepository">Repository để truy cập dữ liệu giới tính từ database</param>
        /// <param name="mapper">AutoMapper để ánh xạ Entity sang DTO</param>
        public GenderService(IGenderRepository genderRepository, IMapper mapper)
        {
            _genderRepository = genderRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách tất cả các giới tính
        /// </summary>
        /// <returns>Danh sách GenderViewDto chứa thông tin tất cả giới tính</returns>
        public async Task<List<GenderViewDto>> GetAllGendersAsync()
        {
            var response = await _genderRepository.GetAllAsync();
            var result =  _mapper.Map<List<GenderViewDto>>(response);
            return result;
        }
    }
}
