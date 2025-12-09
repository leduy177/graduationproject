using Business.Page;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IClubServices
    {
        Task<IEnumerable<Club>> GetAll();
        Task<IEnumerable<Club>> GetAllActiveClub();

        Task<PageResult<Club>> GetAllPaging(string? keyword, Pagination pagination);

        Task<PageResult<Club>> GetAllActiveClubPaging(string? keyword, Pagination pagination);


        Task<Club> GetById(int id);
        Task<ClubInfomation> GetClubInformationById(int ClubId);
        Task<string> CountOfActiveClubsByUserId(UserAccount account);
        Task<IEnumerable<(Club Club, string Role)>> GetClubsByUserWithRole(UserAccount user);


    }
}
