using Business.IServices;
using Business.Page;
using Data.Data;
using Microsoft.AspNetCore.Identity;
using Model.IRepository;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ClubServices:IClubServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Club> _clubRepository;
        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;

        private readonly IBaseRepositoty<ClubInfomation> _clubInforRepository;
        private readonly UserManager<UserAccount> _userManager;

        public ClubServices(IDBContext dbContext, IBaseRepositoty<Club> clubRepository,
            IBaseRepositoty<ClubInfomation> clubInforRepository, UserManager<UserAccount> userManager,
            IBaseRepositoty<ClubAccount> clubAccountRepository)
        {
            _dbContext = dbContext;
            _clubRepository = clubRepository;
            _clubInforRepository = clubInforRepository;
            _userManager = userManager;
            _clubAccountRepository = clubAccountRepository;
        }
        public ClubServices()
        {

        }
        public async Task<IEnumerable<Club>> GetAll()
        {
            var list = await _clubRepository.GetAllAsync();
            return list;
        }
        public async Task<IEnumerable<Club>> GetAllActiveClub()
        {
            var list = await _clubRepository.GetAllAsync(x=>x.IsActive==1, x=>x.Style);
            return list;
        }

        public async Task<Club> GetById(int id)
        {
            var check = await _clubRepository.GetByIdAsync(id);
            
            return check;
        }

        public async Task<ClubInfomation> GetClubInformationById(int ClubId)
        {
            var check = await _clubInforRepository.GetByIdAsync(x=>x.ClubId==ClubId);
            return check;
        }

        public async Task<string> CountOfActiveClubsByUserId(UserAccount account)
        {
           int count = await _clubAccountRepository.CountAsync(x=>x.UserAccountId==account.Id &&x.IsActive==1);
            if (count > 3)
            {
                return "Bạn đang là thành viên của 3 câu lạc bộ đang hoạt động, không thể đăng ký thêm ";
            }
            return "Kiểm tra hợp lệ";
        }

        public async Task<PageResult<Club>> GetAllPaging(string? keyword, Pagination pagination)
        {
            var list = await _clubRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Name.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Club>.ToPageResult(pagination, list);
            return new PageResult<Club>(pagination, result);
        }

        public async Task<PageResult<Club>> GetAllActiveClubPaging(string? keyword, Pagination pagination)
        {
            var list = await _clubRepository.GetAllAsync(x => x.IsActive == 1);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Name.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Club>.ToPageResult(pagination, list);
            return new PageResult<Club>(pagination, result);

        }
        public async Task<IEnumerable<(Club Club, string Role)>> GetClubsByUserWithRole(UserAccount user)
        {
            // Lấy tất cả ClubAccount mà user tham gia
            var clubAccounts = await _clubAccountRepository.GetAllAsync(
                x => x.UserAccountId == user.Id && x.IsActive == 1,
                x => x.Club,
                x => x.Club.Style,
                x => x.ClubPost // ✅ Lấy thông tin chức vụ
            );

            // Trả về tuple (Club, RoleName)
            var result = clubAccounts.Select(ca =>
            {
                var roleName = ca.ClubPost?.Name ?? "Thành viên";
                return (ca.Club, roleName);
            }).ToList();


            return result;
        }


    }
}
