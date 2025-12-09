using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface ITypeActivityServices
    {
        // Get All Type
        Task<IEnumerable<TypeActivity>> GetAllTypeActivityNeedApprove();

        Task<IEnumerable<TypeActivity>> GetAllTypeActivityNotNeedApprove();

        Task<IEnumerable<TypeActivity>> GetAllTypeGroupActivityNeedApprove();
    }
}
