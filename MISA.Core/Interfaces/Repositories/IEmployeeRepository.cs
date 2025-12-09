using MISA.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Interfaces.Repositories
{
    public interface IEmployeeRepository: IBaseRepository<Employee>
    {
        Task<List<Employee>> GetEmployeesPagingAsync(int page, int pageSize);
        Task<int> CountAsync(string? data = null);
        Task<string> GetLatestEmployeeCode();
        Task<List<Employee>> FilterEmployeesPagingAsync(string data, int page, int pageSize);
    }
}
