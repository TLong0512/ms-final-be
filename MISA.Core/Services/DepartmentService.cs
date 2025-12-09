using AutoMapper;
using MISA.Core.Dtos.DepartmentDtos;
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
    /// Description: Service dành cho entity Department, thực hiện các logic nghiệp vụ liên quan đến phòng ban.
    ///              Kết nối giữa Controller và Repository, xử lý dữ liệu và ánh xạ sang DTO.
    /// </summary>
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;
        
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo DepartmentService
        /// </summary>
        /// <param name="departmentRepository">Repository để truy cập dữ liệu phòng ban từ database</param>
        /// <param name="mapper">AutoMapper để ánh xạ Entity sang DTO</param>
        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            this._mapper = mapper;
        }

        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Lấy danh sách tất cả các phòng ban
        /// </summary>
        /// <returns>Danh sách DepartmentViewDto chứa thông tin tất cả phòng ban</returns>
        public async Task<List<DepartmentViewDto>> GetAllDepartmentsAsync()
        {
            var response = await _departmentRepository.GetAllAsync();
            var result = _mapper.Map<List<DepartmentViewDto>>(response);
            return result;
        }
    }
}
