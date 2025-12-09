using Business.DTOs.AssignTask;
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
    public class AssignTaskByClubLeader : IAssignTaskByClubLeader
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Club> _clubRepository;
        private readonly IBaseRepositoty<Group> _groupRepository;

        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;

        private readonly IBaseRepositoty<Activity> _activityRepository;

        private readonly IBaseRepositoty<ActivityDetail> _activityDetailRepository;

        private readonly IBaseRepositoty<FileStorage> _fileStorageRepository;

        private readonly IBaseRepositoty<GroupAction> _groupActionRepository;

        public AssignTaskByClubLeader(IDBContext dbContext, IBaseRepositoty<Club> clubRepository,
            IBaseRepositoty<Activity> activityRepository, IBaseRepositoty<ClubAccount> clubAccountRepository,
            IBaseRepositoty<ActivityDetail> activityDetailRepository, IBaseRepositoty<FileStorage> fileStorageRepository,
            IBaseRepositoty<GroupAction> groupActionRepository,IBaseRepositoty<Group> groupRepository)
        {
            _dbContext = dbContext;
            _clubRepository = clubRepository;
            _activityRepository = activityRepository;
            _clubAccountRepository = clubAccountRepository;
            _activityDetailRepository = activityDetailRepository;
            _fileStorageRepository = fileStorageRepository;
            _groupActionRepository = groupActionRepository;
            _groupRepository = groupRepository;
        }


        public async Task<string> AssignTaskToGroup(AssignTaskToGroupDTO dto, UserAccount account, int detailId, int groupId)
        {
            if (dto == null) { return "Yêu cầu nhâp đầy đủ mẫu Task"; }

            var detail=await _activityDetailRepository.GetByIdAsync(x=>x.Id==detailId);
           
            var group= await _groupRepository.GetByIdAsync(x=> x.Id==groupId );

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.UserAccountId == account.Id
         && x.IsActive == 1);

            if (detail == null || group == null)
            {
                return " Không tìm thấy Activity Detail và Group để Assign ";
            }
            GroupAction action = new GroupAction
            {
                GroupId = groupId,
                ActionOfClubId = detailId,
                StartDate = DateTime.Now,
                DeadLine = dto.DeadLine,
                Title = dto.Title,
                Description = dto.Description,
                IsActive = true
            };
            await _groupActionRepository.CreateAsync(action);

            if (dto.Documents != null && dto.Documents.Any())
            {
                var files = dto.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    GroupActionId= action.Id,

                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo Assign thành công ";
        }

        public async Task<string> AssignTaskToMember(AssignTaskToGroupDTO dto, UserAccount account, int detailId, int clubAccountId)
        {
            if (dto == null) { return "Yêu cầu nhâp đầy đủ mẫu Task"; }

            var detail = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId);


            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.UserAccountId == account.Id && x.Id == clubAccountId
         && x.IsActive == 1);

            if (detail == null || clubAccount == null)
            {
                return " Không tìm thấy Activity Detail và Group để Assign ";
            }
            MemberAction action = new MemberAction
            {
                AccountId = clubAccount.Id,
                ActiveDetailId=detail.Id,
                StartDate = DateTime.UtcNow,
                DeadLine=dto.DeadLine,
               Title= dto.Title,
               Description= dto.Description,
               IsActive=true,

            };
            //await _groupActionRepository.CreateAsync(action);

            if (dto.Documents != null && dto.Documents.Any())
            {
                var files = dto.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    GroupActionId = action.Id,

                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo Assign thành công ";
        }
        public async Task<string> Cancel(UserAccount account, int actionId)
        {
           var action= await _groupActionRepository.GetByIdAsync(x=>x.Id==actionId);

            if (action == null)
            {
                return "Không tìm thấy Task ";
            }
            action.IsActive = false;
            await _groupActionRepository.UpdateASync(action);
            return "Cancel task thành công";

        }

        public async Task<PageResult<GroupAction>> getAllTask(string? keyword, Pagination pagination, int detailId)
        {
            var list = await _groupActionRepository.GetAllAsync(x => x.ActionOfClubId == detailId);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<GroupAction>.ToPageResult(pagination, list);
            return new PageResult<GroupAction>(pagination, result);
        }

        public async Task<PageResult<GroupAction>> getAllTaskByGroup(string? keyword, Pagination pagination, int groupId)
        {
            var list = await _groupActionRepository.GetAllAsync(x => x.GroupId == groupId);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<GroupAction>.ToPageResult(pagination, list);
            return new PageResult<GroupAction>(pagination, result);
        }

        public async Task<PageResult<GroupAction>> getAllTaskByIdByGroup(string? keyword, Pagination pagination, int groupId, int actionId)
        {
            var list = await _groupActionRepository.GetAllAsync(x => x.GroupId == groupId && x.ActionOfClubId==actionId);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<GroupAction>.ToPageResult(pagination, list);
            return new PageResult<GroupAction>(pagination, result);
        }

        public async Task<string> UpdateTaskToGroup(AssignTaskToGroupDTO dto, UserAccount account, int actionId, int groupId)
        {
            if (dto == null)
            {
                return "Yêu cầu nhập đầy đủ thông tin để cập nhật Task";
            }

            // Lấy thông tin Task (GroupAction) hiện tại

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.UserAccountId == account.Id);
            var existingAction = await _groupActionRepository.GetByIdAsync(x => x.Id == actionId && x.IsActive == true);
            if (existingAction == null)
            {
                return "Không tìm thấy Task cần cập nhật";
            }

            // Cập nhật thông tin task
            existingAction.Title = dto.Title ?? existingAction.Title;
            existingAction.Description = dto.Description ?? existingAction.Description;

            if (dto.DeadLine.HasValue)
            {
                existingAction.DeadLine = dto.DeadLine.Value;
            }
            existingAction.UpdateAt = DateTime.UtcNow;

            await _groupActionRepository.UpdateASync(existingAction);


            // Nếu có upload lại file mới
            if (dto.Documents != null && dto.Documents.Any())
            {
                // Xóa file cũ (nếu cần) – tùy vào yêu cầu nghiệp vụ
                var oldFiles = await _fileStorageRepository.GetAllAsync(x => x.GroupActionId == existingAction.Id
                );
                
                // Thêm file mới
                var newFiles = dto.Documents.Select(file => new FileStorage
                {
                    FileName = file.Name,
                    FileUrl = file.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),    
                }).ToList();

                await _fileStorageRepository.CreateAsync(newFiles);
            }

            return "Cập nhật Task thành công";
        }
    }
}
