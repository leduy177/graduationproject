using Business.IServices;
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
    public class TypeActivityServices : ITypeActivityServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Club> _clubRepository;

        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;

        private readonly IBaseRepositoty<Activity> _activityRepository;

        private readonly IBaseRepositoty<ActivityDetail> _activityDetailRepository;

        private readonly IBaseRepositoty<FileStorage> _fileStorageRepository;
        private readonly IBaseRepositoty<TypeActivity> _typeActivityRepository;



        public TypeActivityServices(IDBContext dbContext, IBaseRepositoty<Club> clubRepository,
            IBaseRepositoty<Activity> activityRepository, IBaseRepositoty<ClubAccount> clubAccountRepository,
            IBaseRepositoty<ActivityDetail> activityDetailRepository, IBaseRepositoty<FileStorage> fileStorageRepository
            , IBaseRepositoty<TypeActivity> typeActivity)
        {
            _dbContext = dbContext;
            _clubRepository = clubRepository;
            _activityRepository = activityRepository;
            _clubAccountRepository = clubAccountRepository;
            _activityDetailRepository = activityDetailRepository;
            _fileStorageRepository = fileStorageRepository;
            _typeActivityRepository = typeActivity;
        }

        public async Task<IEnumerable<TypeActivity>> GetAllTypeActivityNeedApprove()
        {
            var list = await _typeActivityRepository.GetAllAsync(x => x.IsActive == 1 &&x.Level== LevelApprove.school);
            return list;
        }

        public async Task<IEnumerable<TypeActivity>> GetAllTypeActivityNotNeedApprove()
        {
            var list = await _typeActivityRepository.GetAllAsync(x => x.IsActive == 1 && x.Level==LevelApprove.club);
            return list;
        }

        public async Task<IEnumerable<TypeActivity>> GetAllTypeGroupActivityNeedApprove()
        {
            var list = await _typeActivityRepository.GetAllAsync(x => x.IsActive == 1 && x.Level == LevelApprove.group);
            return list;
        }
    }
}
