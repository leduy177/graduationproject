using Business.Page;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IFileStorageServices
    {

        Task<PageResult<FileStorage>> GetAllDoccumentByActivityId(string? keyword, Pagination pagination,int activityId);

        Task<PageResult<FileStorage>> GetAllDoccumentByActivityDetalId(string? keyword, Pagination pagination, int activityDetalId);

       

    }
}
