using Business.Page;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IGroupServices
    {
        Task<IEnumerable<Group>> GetAllGroupActiveOfClub(int club);
        Task<PageResult<Group>> GetAllGroupActiveOfClubPaging(string? keyword, Pagination pagination, int club);
    }
}
