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
    public class FileStorageServices : IFileStorageServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Group> _groupRepository;

        private readonly IBaseRepositoty<ClubInfomation> _clubInforRepository;
        private readonly IBaseRepositoty<FileStorage> _fileStorageRepository;

        public FileStorageServices(IDBContext dbContext, IBaseRepositoty<Group> groupRepository,
            IBaseRepositoty<ClubInfomation> clubInforRepository, IBaseRepositoty<FileStorage> fileStorageRepository)
        {
            _dbContext = dbContext;
            _groupRepository = groupRepository;
            _clubInforRepository = clubInforRepository;
            _fileStorageRepository = fileStorageRepository;
        }
        public async Task<PageResult<FileStorage>> GetAllDoccumentByActivityDetalId(string? keyword, Pagination pagination, int activityDetalId)
        {
            var list = await _fileStorageRepository.GetAllAsync(x => x.ActivityDetailId==activityDetalId);


            pagination.TotalCount = list.Count();
            var result = PageResult<FileStorage>.ToPageResult(pagination, list);
            return new PageResult<FileStorage>(pagination, result);
        }

        public async Task<PageResult<FileStorage>> GetAllDoccumentByActivityId(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _fileStorageRepository.GetAllAsync(x => x.ActivityId == activityId);


            pagination.TotalCount = list.Count();
            var result = PageResult<FileStorage>.ToPageResult(pagination, list);
            return new PageResult<FileStorage>(pagination, result);
        }
    }
}
