using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IUserAccountServices
    {
        Task<IEnumerable<UserAccount>> GetAllActiveAccount();

        
    }
}
