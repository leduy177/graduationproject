using Business.IServices;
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
    public class ClubAccountServices : IClubAccountServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Club> _clubRepository;
        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;

      
        private readonly UserManager<UserAccount> _userManager;

        public ClubAccountServices(IDBContext dbContext, IBaseRepositoty<Club> clubRepository,
           UserManager<UserAccount> userManager,
            IBaseRepositoty<ClubAccount> clubAccountRepository)
        {
            _dbContext = dbContext;
            _clubRepository = clubRepository;
            _userManager = userManager;
            _clubAccountRepository = clubAccountRepository;
        }
        public async Task<IEnumerable<ClubAccount>> GetAllActiveClubAccountByUserAccountId(int id)
        {
            var clubAccountList= await _clubAccountRepository.GetAllAsync(x=>x.UserAccountId==id);
            if (clubAccountList == null)
                return null;

            return clubAccountList;
        }

    }
}
