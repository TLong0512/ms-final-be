using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Interfaces.DBContext
{
    public interface IDBContext
    {
        IDbConnection CreateConnection();
    }
}
