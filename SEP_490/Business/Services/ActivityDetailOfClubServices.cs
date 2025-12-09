using Business.DTOs.ActivityOfClub;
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
    public class ActivityDetailOfClubServices: IActiveDetailOfClubServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Club> _clubRepository;

        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;

        private readonly IBaseRepositoty<Activity> _activityRepository;

        private readonly IBaseRepositoty<ActivityDetail> _activityDetailRepository;

        private readonly IBaseRepositoty<FileStorage> _fileStorageRepository;

        public ActivityDetailOfClubServices(IDBContext dbContext, IBaseRepositoty<Club> clubRepository,
            IBaseRepositoty<Activity> activityRepository, IBaseRepositoty<ClubAccount> clubAccountRepository,
            IBaseRepositoty<ActivityDetail> activityDetailRepository, IBaseRepositoty<FileStorage> fileStorageRepository)
        {
            _dbContext = dbContext;
            _clubRepository = clubRepository;
            _activityRepository = activityRepository;
            _clubAccountRepository = clubAccountRepository;
            _activityDetailRepository = activityDetailRepository;
            _fileStorageRepository = fileStorageRepository;
        }

        //xxx
        public async Task<string> GroupLeaderCreateNewActivityDetail(CreateActivityDetailDTO request, UserAccount account,
            int activityId)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ";

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.UserAccountId == account.Id
            && x.IsActive == 1);
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.ActivityId == activityId
            );
            var activity1 = await _activityRepository.GetByIdAsync(x => x.Status == Status.PendingLeader
           );

            if (clubAccount == null && activity == null && activity1 == null)
            {
                return "Không đủ điều kiện để tạo ";
            }

            ActivityDetail activityde = new ActivityDetail()
            {
                ActivityId = activityId,
                Title = request.Title,
                Description = request.Description,
                AssignedTo = clubAccount.Id,
                Status = Status.PendingLeader,
                StartTime = request.StartDate,
                EndTime = request.EndDate,
                

            };
            await _activityDetailRepository.CreateAsync(activityde);


            if (request.Documents != null && request.Documents.Any())
            {
                var files = request.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    ActivityId = activityde.ActivityId,
                    ActivityDetailId = activityde.Id
                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo đơn thành công , chờ duyệt ";
        }

        public async Task<string> ClubLeaderCreateNewActivityDetailNeedApprove(CreateActivityDetailDTO request, UserAccount account, int activityId)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ";

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.UserAccountId == account.Id
            && x.IsActive == 1);
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.ActivityId == activityId
            );
            var activity1 = await _activityRepository.GetByIdAsync(x => x.Status == Status.PendingManager
          );
            if (clubAccount == null &&  activity == null && activity1==null)
            {
                return "Không đủ điều kiện để tạo ";
            }

            ActivityDetail activityde = new ActivityDetail()
            {
                ActivityId = activityId,
                Title = request.Title,
                Description = request.Description,
                AssignedTo = clubAccount.Id,
                Status = Status.PendingManager,
                StartTime = request.StartDate,
                EndTime = request.EndDate,

            };
            await _activityDetailRepository.CreateAsync(activityde);


            if (request.Documents != null && request.Documents.Any())
            {
                var files = request.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    ActivityId = activityde.ActivityId,
                    ActivityDetailId = activityde.Id
                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo đơn thành công , chờ duyệt ";
        }
        public async Task<string> ClubLeaderCreateNewActivityDetailNotNeedApprove(CreateActivityDetailDTO request, UserAccount account, int activityId)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ";

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.UserAccountId == account.Id
            && x.IsActive == 1);
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.ActivityId == activityId
            );
            
            if (clubAccount == null && activity == null)
            {
                return "Không đủ điều kiện để tạo ";
            }

            ActivityDetail activityde = new ActivityDetail()
            {
                ActivityId = activityId,
                Title = request.Title,
                Description = request.Description,
                AssignedTo = clubAccount.Id,
                Status = Status.NotStarted,
                StartTime = request.StartDate,
                EndTime = request.EndDate,

            };
            await _activityDetailRepository.CreateAsync(activityde);


            if (request.Documents != null && request.Documents.Any())
            {
                var files = request.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    ActivityId = activityde.ActivityId,
                    ActivityDetailId = activityde.Id
                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo đơn thành công , chờ duyệt ";
        }

        public async Task<string> UpdateActivityDetailRequest(CreateActivityDetailDTO dto, UserAccount account, int detailId, int activityId)
        {
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.ActivityId == activityId && x.Id == detailId
            && x.Status == Status.PendingLeader );
            if (activity == null)
            {
                return "Không tìm thấy đơn đăng ký";
            }
            else
            {
                activity.Title = dto.Title;
                activity.Description = dto.Description;
                activity.StartTime = dto.StartDate;
                activity.EndTime = dto.EndDate;
              

                await _activityDetailRepository.UpdateASync(activity);
                return "Update thành công";
            }
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailApproved(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.NotStarted
            || x.Status==Status.InProgress || x.Status==Status.Finished,
          x => x.Activity,
          x => x.AssignedToNavigation);
           
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        //xxx
        public async Task<PageResult<ActivityDetail>> getAllActivityDetailPendingLeaderApprove(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.PendingLeader,
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailPendingManagerApprove(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.PendingManager,
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailIsActiveByActivity(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.InProgress,
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailCreatedByActivity(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.Finished,
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }
        public async Task<PageResult<ActivityDetail>> getAllActivityDetailIsActive(string? keyword, Pagination pagination)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.Status == Status.InProgress,
         x => x.Activity,
         x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }
        public async Task<PageResult<ActivityDetail>> getAllActivityDetailFinished(string? keyword, Pagination pagination)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.Status == Status.Finished,
         x => x.Activity,
         x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }
        public async Task<PageResult<ActivityDetail>> getAllActivityDetailNotStart(string? keyword, Pagination pagination)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.Status == Status.Finished,
         x => x.Activity,
         x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }
      

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailNotStartByActivity(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.NotStarted,
            
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailPendingAndActiveByActivity(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.NotStarted
            || x.Status == Status.InProgress ,
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        //xxx
        public async Task<PageResult<ActivityDetail>> getAllActivityDetailLeaderReject(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.RejectedByLeader,
          x => x.Activity,
          x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailManagerReject(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.RejectedByManager,
           x => x.Activity,
           x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailReject(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.RejectedByManager ||
            x.Status== Status.RejectedByLeader,
            x => x.Activity,
            x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailCancel(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId && x.Status == Status.Cancelled,
           x => x.Activity,
           x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }
        //xxx
        public async Task<string> ApproveActivityDetailRequestByLeader(int activityId, int detailId, UserAccount account)
        {
            var activitydetail = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId && x.ActivityId == activityId
            && x.Status == Status.PendingLeader);
            if (activitydetail == null) return "Không tìm thấy Request tạo activitydetail";

            activitydetail.Status = Status.NotStarted;
            activitydetail.IsActive = true;
            await _activityDetailRepository.UpdateASync(activitydetail);
            return "Activity Detail Request đã được Manager phê duyệt";
        }

        public async Task<string> ApproveActivityDetailRequestByManager(int activityId, int detailId, UserAccount account)
        {
            var activitydetail = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId && x.ActivityId == activityId
            && x.Status == Status.PendingManager);
            if (activitydetail == null) return "Không tìm thấy Request tạo activitydetail";

            activitydetail.Status = Status.NotStarted;
            activitydetail.IsActive = true;
            await _activityDetailRepository.UpdateASync(activitydetail);
            return "Activity Detail Request đã được Manager phê duyệt";
        }
        //xxx
        public async Task<string> RejectActivityDetailRequestByLeader(int activityId, int detailId, UserAccount account)
        {
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId && x.ActivityId == activityId
           && x.Status == Status.PendingLeader);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.RejectedByLeader;
            await _activityDetailRepository.UpdateASync(activity);
            return "Activity Request đã bị Leader từ chối ";
        }

        public async Task<string> RejectActivityDetailRequestByManager(int activityId, int detailId, UserAccount account)
        {
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId && x.ActivityId == activityId
           && x.Status == Status.PendingManager);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.RejectedByManager;
            await _activityDetailRepository.UpdateASync(activity);
            return "Activity Request đã bị Manager từ chối ";
        }

        public async Task<string> CancelActivityDetailByLeader(int activityId, int detailId, UserAccount account)
        {
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId && x.ActivityId == activityId
          && x.Status == Status.NotStarted || x.Status == Status.InProgress);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.Cancelled;
            await _activityDetailRepository.UpdateASync(activity);
            return "Activity Request đã bị Leader hủy ";
        }

        public async Task<string> CancelActivityDetailByManager(int activityId, int detailId, UserAccount account)
        {
            var activity = await _activityDetailRepository.GetByIdAsync(x => x.Id == detailId && x.ActivityId == activityId
         && x.Status == Status.NotStarted || x.Status == Status.InProgress);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.Cancelled;
            await _activityDetailRepository.UpdateASync(activity);
            return "Activity Request đã bị Manager hủy ";
        }

        public async Task<Status> GetStatusOfActivityDetail(int detailId)
        {
            var activityDetail = await _activityDetailRepository.GetByIdAsync(detailId);
            if (activityDetail == null)
                throw new ArgumentException("Không tìm thấy hoạt động chi tiết");

            return activityDetail.Status.Value;
        }

        public async Task<string> ChangeStatusOfActivityDetail(int detailId)
        {

          /*  var today = DateOnly.FromDateTime(DateTime.Now);*/
          var today= DateTime.Today;

            var Active = await _activityDetailRepository.GetByIdAsync(detailId);
            if (Active == null)
            {
                return "Không tìm thấy hoạt động ";
            }
            

            if (today >= Active.StartTime && today <= Active.EndTime)
            {
                Active.Status = Status.InProgress;
                await _activityDetailRepository.UpdateASync(Active);
            }

            if (today > Active.EndTime)
            {
                Active.Status = Status.Finished;
                await _activityDetailRepository.UpdateASync(Active);
            }

            return "Update Status của hoạt động thành công";
        }

        public async Task<string> ChangeStatusOfActivityDetail()
        {
            var today = DateTime.Today;
            var Active = await _activityDetailRepository.GetAllAsync();

            if (Active == null)
            {
                return "Không tìm thấy danh sách hoạt động ";
            }
            foreach (var activity in Active)
            {
               

                if (today >= activity.StartTime && today <= activity.EndTime)
                {
                    activity.Status = Status.InProgress;
                    await _activityDetailRepository.UpdateASync(activity);
                }

                if (today > activity.EndTime)
                {
                    activity.Status = Status.Finished;
                    await _activityDetailRepository.UpdateASync(activity);
                }
            }

            return "Update Status của sự kiện thành công";
        }

        public async Task<string> CheckStatusOfActivityDetail(int detailId)
        {
            var today = DateTime.Today;
            var Active = await _activityDetailRepository.GetByIdAsync(detailId);
            if (Active == null)
            {
                return "Không tìm thấy hoạt động ";
            }
          

            string status;

            if (today < Active.StartTime)
                status = "NotStarted";
            else if (today >= Active.StartTime && today <= Active.EndTime)
                status = "InProgress";
            else
                status = "Finished";

            return status;
        }

        public async Task<ActivityDetail> getActivityDetailByDetailId(int detailId)
        {
            var acDetail= await _activityDetailRepository.GetByIdAsync( detailId);
            return acDetail;
        }

        public async Task<PageResult<ActivityDetail>> getAllActivityDetailByActivityId(string? keyword, Pagination pagination, int activityId)
        {
            var list = await _activityDetailRepository.GetAllAsync(x => x.ActivityId == activityId,
           x => x.Activity,
           x => x.AssignedToNavigation);

            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<ActivityDetail>.ToPageResult(pagination, list);
            return new PageResult<ActivityDetail>(pagination, result);
        }

       
       
    }
}
