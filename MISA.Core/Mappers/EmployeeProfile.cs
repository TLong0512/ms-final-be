using AutoMapper;
using MISA.Core.Dtos.EmployeeDtos;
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
    /// Description: Profile AutoMapper cho entity Employee và tất cả các DTO tương ứng.
    ///              Định cấu hình ánh xạ hai chiều giữa Employee và các DTO (View, Add, Update, Detail).
    /// </summary>
    public class EmployeeProfile : Profile
    {
        /// <summary>
        /// Created By: Nguyễn Thanh Long
        /// Created Date: 09-12-2025
        /// Constructor - Khởi tạo và cấu hình ánh xạ cho Employee
        /// </summary>
       public EmployeeProfile()
       {
            // Ánh xạ hai chiều giữa Employee entity và EmployeeViewDto (dùng để hiển thị danh sách)
            CreateMap<Employee, EmployeeViewDto>().ReverseMap();
            
            // Ánh xạ hai chiều giữa Employee entity và EmployeeAddDto (dùng để thêm nhân viên)
            CreateMap<Employee, EmployeeAddDto>().ReverseMap();
            
            // Ánh xạ hai chiều giữa Employee entity và EmployeeUpdateDto (dùng để cập nhật nhân viên)
            CreateMap<Employee, EmployeeUpdateDto>().ReverseMap();
            
            // Ánh xạ hai chiều giữa Employee entity và EmployeeDetailDto (dùng để lấy chi tiết nhân viên)
            CreateMap<Employee, EmployeeDetailDto>().ReverseMap();
       }
    }
}
