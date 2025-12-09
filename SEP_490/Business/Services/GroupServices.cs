using Business.IServices;
using Business.Page;
using Data.Data;
using Model.IRepository;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class GroupServices : IGroupServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Group> _groupRepository;

        private readonly IBaseRepositoty<ClubInfomation> _clubInforRepository;

        public GroupServices(IDBContext dbContext, IBaseRepositoty<Group> groupRepository, 
            IBaseRepositoty<ClubInfomation> clubInforRepository)
        {
            _dbContext = dbContext;
            _groupRepository = groupRepository;
            _clubInforRepository = clubInforRepository;
        }
        public GroupServices()
        {

        }
        public async Task<IEnumerable<Group>> GetAllGroupActiveOfClub(int club)
        {

            var list = await _groupRepository.GetAllAsync(x =>x.ClubId==club && x.IsActive == 1);
            return list;
        }

        public async Task<PageResult<Group>> GetAllGroupActiveOfClubPaging(string? keyword, Pagination pagination, int club)
        {
            var list = await _groupRepository.GetAllAsync(x => x.ClubId == club && x.IsActive == 1);


            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Name.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Group>.ToPageResult(pagination, list);
            return new PageResult<Group>(pagination, result);
        }
    }
}
