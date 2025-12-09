using Business.DTOs.ActivityOfClub;
using Business.Hubs;
using Business.IServices;
using Business.Page;
using Data.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Model.IRepository;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ActiveOfClubServices : IActivityOfClubServices
    {
        private readonly IDBContext _dbContext;
        // private readonly IAppDBContext _appDBContext;
        private readonly IBaseRepositoty<Club> _clubRepository;

        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;

        private readonly IBaseRepositoty<Activity> _activityRepository;

        private readonly IBaseRepositoty<ActivityDetail> _activityDetailRepository;

        private readonly IBaseRepositoty<FileStorage> _fileStorageRepository;
        private readonly IBaseRepositoty<TypeActivity> _typeActivityRepository;

        private const string NotifyEvent = "ReceiveNotification";
        // Hub SignalR
        private readonly IHubContext<NotificationHub> _hub;

        public ActiveOfClubServices(IDBContext dbContext, IBaseRepositoty<Club> clubRepository,
            IBaseRepositoty<Activity> activityRepository, IBaseRepositoty<ClubAccount> clubAccountRepository,
            IBaseRepositoty<ActivityDetail> activityDetailRepository, IBaseRepositoty<FileStorage> fileStorageRepository
            , IBaseRepositoty<TypeActivity> typeActivity, IHubContext<NotificationHub> hub)
        {
            _dbContext = dbContext;
            _clubRepository = clubRepository;
            _activityRepository = activityRepository;
            _clubAccountRepository = clubAccountRepository;
            _activityDetailRepository = activityDetailRepository;
            _fileStorageRepository = fileStorageRepository;
            _typeActivityRepository = typeActivity;
            _hub = hub;
        }
        private async Task NotifyUserAsync(int userAccountId, object payload)
        {
            await _hub.Clients.Group($"user:{userAccountId}")
                              .SendAsync("ReceiveNotification", payload);
        }
        // ==================== PRIVATE: Notify ClubLeader ====================
        // Gửi thông báo tới ClubLeader (ClubPostId = 1), cùng ClubId, đang active
        private async Task NotifyClubLeaderAsync(int clubId, object payload)
        {
            // Nếu CLB có nhiều leader, có thể chuyển sang GetListAsync để gửi cho tất cả
            var clubLeader = await _clubAccountRepository.GetByIdAsync(x =>
                x.ClubId == clubId &&
                x.ClubPostId == 1 &&   // ClubLeader
                x.IsActive == 1
            );

            if (clubLeader != null)
            {
                var toUserId = clubLeader.UserAccountId.ToString();

                // ✅ Hub của bạn add vào group "user:{userId}" => gửi theo Group để chắc chắn
                await _hub.Clients.Group($"user:{toUserId}")
                    .SendAsync(NotifyEvent, payload);

                // (Tuỳ chọn) Nếu bạn cũng muốn gửi kiểu mặc định theo UserIdProvider:
                // await _hub.Clients.User(toUserId).SendAsync(NotifyEvent, payload);
            }
        }
        public async  Task<PageResult<Activity>> getAllActivityApproved(string? keyword, Pagination pagination, int ClubId)
        {
          var list= await _activityRepository.GetAllAsync(x=>x.ClubId== ClubId && x.Status==Status.Finished || x.Status==Status.InProgress 
          || x.Status==Status.NotStarted,
          x=>x.Type,
          x=>x.Club,
           x => x.Group,
           x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        // xxx
        public async Task<PageResult<Activity>> getAllActivityPendingLeaderApprove(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.PendingLeader,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityPendingManagerApprove(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.PendingManager,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityIsActive(string? keyword, Pagination pagination, int ClubId)
        {
           var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.InProgress,
           x => x.Type,
            x => x.Club,
             x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityIsActiveApproveByLeader(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.InProgress &&
            x.Type.Level== LevelApprove.club,
           x => x.Type,
            x => x.Club,
             x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);

        }
        public async Task<PageResult<Activity>> getAllActivityIsActiveApproveByManager(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.InProgress &&
            x.Type.Level==LevelApprove.school,
          x => x.Type,
           x => x.Club,
            x => x.Group,
           x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityCreated(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.Finished,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityCreatedApproveByLeader(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.Finished &&
            x.Type.Level == LevelApprove.club,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityCreatedApproveByManager(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.Finished
            &&
            x.Type.Level == LevelApprove.school,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }


        public async Task<PageResult<Activity>> getAllActivityNotStart(string? keyword, Pagination pagination, int ClubId)
        {
           var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.NotStarted,
          x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityNotStartApproveByLeader(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.NotStarted &&
            x.Type.Level == LevelApprove.club,
           x => x.Type,
            x => x.Club,
             x => x.Group,
             x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityNotStartApproveByManager(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.NotStarted &&
            x.Type.Level == LevelApprove.school,
           x => x.Type,
            x => x.Club,
             x => x.Group,
             x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityPendingAndActive(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.NotStarted 
            || x.Status==Status.InProgress,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        //xxx
        public async Task<PageResult<Activity>> getAllActivityLeaderReject(string? keyword, Pagination pagination, int ClubId)
        {
            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.RejectedByLeader,
          x => x.Type,
         x => x.Club,
          x => x.Group,
          x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityManagerReject(string? keyword, Pagination pagination, int ClubId)
        {
              var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.RejectedByManager,
            x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityReject(string? keyword, Pagination pagination, int ClubId)
        {
             var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.RejectedByManager || 
             x.Status==Status.RejectedByLeader,
           x => x.Type,
           x => x.Club,
            x => x.Group,
            x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        public async Task<PageResult<Activity>> getAllActivityCancel(string? keyword, Pagination pagination, int ClubId)
        {
               var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.Cancelled,
             x => x.Type,
          x => x.Club,
           x => x.Group,
           x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }

        //xxx
        public async Task<string> ApproveActivityRequestByLeader(int clubId, int activityId, UserAccount account)
        {

            var activity = await _activityRepository.GetByIdAsync(x => x.ClubId == clubId && x.ActivityId == activityId
            && x.Status == Status.PendingLeader);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.PendingManager;
            activity.IsActive= true;
            await _activityRepository.UpdateASync(activity);
            return "Activity Request đã được Leader phê duyệt";

        }

        public async Task<string> ApproveActivityRequestByManager(int clubId, int activityId, UserAccount account)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ClubId == clubId && x.ActivityId == activityId
            && x.Status == Status.PendingManager);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.NotStarted;
            activity.IsActive = true;
            await _activityRepository.UpdateASync(activity);
            return "Activity Request đã được Manager phê duyệt";
        }

        //xxx
        public async Task<string> RejectActivityRequestByLeader(int clubId, int activityId, UserAccount account)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ClubId == clubId && x.ActivityId == activityId
            && x.Status == Status.PendingLeader);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.RejectedByLeader;
            await _activityRepository.UpdateASync(activity);
            return "Activity Request đã bị Leader từ chối ";
        }

        public async Task<string> RejectActivityRequestByManager(int clubId, int activityId, UserAccount account)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ClubId == clubId && x.ActivityId == activityId
            && x.Status == Status.PendingManager);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.RejectedByManager;
            await _activityRepository.UpdateASync(activity);
            return "Activity Request đã bị Manager từ chối ";
        }

        public async Task<string> CancelActivityByLeader(int clubId, int activityId, UserAccount account)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ClubId == clubId && x.ActivityId == activityId
            && x.Status == Status.NotStarted || x.Status == Status.InProgress);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.Cancelled;
            await _activityRepository.UpdateASync(activity);
            return "Activity Request đã bị Leader hủy ";
        }

        public async Task<string> CancelActivityByManager(int clubId, int activityId, UserAccount account)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ClubId == clubId && x.ActivityId == activityId
           && x.Status == Status.NotStarted || x.Status == Status.InProgress);
            if (activity == null) return "Không tìm thấy Request tạo activity";

            activity.Status = Status.Cancelled;
            await _activityRepository.UpdateASync(activity);
            return "Activity Request đã bị Manager hủy ";
        }

        //xxx
        public async Task<PageResult<Activity>> getAllActivityPendingLeaderByType(string? keyword, Pagination pagination, int ClubId, int TypeId)
        {

            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.PendingLeader && x.TypeId == TypeId,
           x => x.Type,
         x => x.Club,
         x => x.Group,
         x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityPendingManagerByType(string? keyword, Pagination pagination, int ClubId, int TypeId)
        {

            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.PendingManager && x.TypeId == TypeId,
           x => x.Type,
         x => x.Club,
         x => x.Group,
         x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityNotStartedByType(string? keyword, Pagination pagination, int ClubId, int TypeId)
        {

            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.NotStarted && x.TypeId == TypeId,
           x => x.Type,
         x => x.Club,
         x => x.Group,
         x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityInprogessByType(string? keyword, Pagination pagination, int ClubId, int TypeId)
        {

            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.InProgress && x.TypeId == TypeId,
           x => x.Type,
         x => x.Club,
         x => x.Group,
         x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<PageResult<Activity>> getAllActivityFinishByType(string? keyword, Pagination pagination, int ClubId, int TypeId)
        {

            var list = await _activityRepository.GetAllAsync(x => x.ClubId == ClubId && x.Status == Status.Finished && x.TypeId == TypeId,
           x => x.Type,
         x => x.Club,
         x => x.Group,
         x => x.CreatedByNavigation);
            if (!string.IsNullOrEmpty(keyword))
            {
                list = list.Where(x => x.Title.ToLower().Contains(keyword.ToLower()));
            }
            pagination.TotalCount = list.Count();
            var result = PageResult<Activity>.ToPageResult(pagination, list);
            return new PageResult<Activity>(pagination, result);
        }
        public async Task<Activity> getActivityById(int ActivityId, int ClubId)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ActivityId == ActivityId && x.ClubId == ClubId,
                x => x.Type,
                x => x.Club,
                x => x.Group,
                x => x.CreatedByNavigation);
            return activity;
        }

        //xxx
        public async Task<string> GroupLeaderCreateNewActivity(CreateActivityDTO request, UserAccount account, int ClubId)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ";

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.ClubId == ClubId && x.UserAccountId == account.Id
            && x.IsActive == 1);

            if (clubAccount == null)
            {
                return "Không đủ điều kiện để tạo ";
            }

            Activity activity = new Activity()
            {
                ClubId = request.ClubId,
                GroupId = request.GroupId,
                Title = request.Title,
                Description = request.Description,
                ActivityDate = request.ActiveDate,
                CreatedBy = clubAccount.Id,
                Status = Status.PendingLeader,
                TypeId = request.TypeId,
                EndDate = request.EndDate,
                MainImage = request.MainImage,
                BackGround = request.BackGround,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Address = request.Address,
                
            };
            await _activityRepository.CreateAsync(activity);
            if (request.Documents != null && request.Documents.Any())
            {
                var files = request.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    ActivityId = activity.ActivityId
                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            // Gửi SignalR đến ClubLeader
            await NotifyClubLeaderAsync(ClubId, new
            {
                type = "ActivityCreated",
                clubId = ClubId,
                activityId = activity.ActivityId,
                title = activity.Title,
                createdByClubAccountId = clubAccount.Id,
                createdByUserId = account.Id,
                createdByName = account.Email, // nếu có
                status = activity.Status,         // 1 = chờ duyệt
                action = new
                {
                    label = "Duyệt hoạt động",
                    url = $"/admin/clubs/{ClubId}/activities/{activity.ActivityId}"
                },
                createdAtUtc = DateTime.UtcNow
            });

            // 2) ✅ Notify ACK cho chính người tạo
            await NotifyUserAsync(account.Id, new
            {
                type = "ActivityCreatedAck",
                message = "Bạn đã tạo hoạt động thành công. Đang chờ ClubLeader duyệt.",
                clubId = ClubId,
                activityId = activity.ActivityId,
                title = activity.Title,
                status = activity.Status, // 1 = pending
                createdAtUtc = DateTime.UtcNow
            });

            return "Tạo đơn thành công , chờ duyệt ";
        }

        public async Task<string> ClubLeaderCreateNewActivityNeedApprove(CreateActivityDTO request, UserAccount account, int ClubId)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ";

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.ClubId == ClubId && x.UserAccountId == account.Id
            && x.IsActive == 1);

            if (clubAccount == null)
            {
                return "Không đủ điều kiện để tạo ";
            }

            Activity activity = new Activity()
            {
                ClubId = request.ClubId,
                GroupId = request.GroupId,
                Title = request.Title,
                Description = request.Description,
                ActivityDate = request.ActiveDate,
                CreatedBy = clubAccount.Id,
                Status = Status.PendingManager,
                TypeId = request.TypeId,
                EndDate = request.EndDate,
                MainImage = request.MainImage,
                BackGround = request.BackGround,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Address= request.Address,
               
            };
            await _activityRepository.CreateAsync(activity);

            if (request.Documents != null && request.Documents.Any())
            {
                var files = request.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    ActivityId = activity.ActivityId
                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo đơn thành công , chờ duyệt ";
        }
        public async Task<string> ClubLeaderCreateNewActivityNotNeedApprove(CreateActivityDTO request, UserAccount account, int ClubId)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ";

            var clubAccount = await _clubAccountRepository.GetByIdAsync(x => x.ClubId == ClubId && x.UserAccountId == account.Id
            && x.IsActive == 1);

            if (clubAccount == null)
            {
                return "Không đủ điều kiện để tạo ";
            }

            Activity activity = new Activity()
            {
                ClubId = request.ClubId,
                GroupId = request.GroupId,
                Title = request.Title,
                Description = request.Description,
                ActivityDate = request.ActiveDate,
                CreatedBy = clubAccount.Id,
                Status = Status.NotStarted,
                TypeId = request.TypeId,
                EndDate = request.EndDate,
                MainImage = request.MainImage,
                BackGround = request.BackGround,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Address = request.Address,
               
            };
            await _activityRepository.CreateAsync(activity);

            if (request.Documents != null && request.Documents.Any())
            {
                var files = request.Documents.Select(dto => new FileStorage
                {
                    FileName = dto.Name,
                    FileUrl = dto.Url,
                    UploadedBy = clubAccount.Id,
                    UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                    ActivityId = activity.ActivityId
                }).ToList();
                await _fileStorageRepository.CreateAsync(files);
            }

            return "Tạo đơn thành công , chờ duyệt ";
        }


        public async Task<string> ChangeStatusOfActivity(int ActiveId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var Active = await _activityRepository.GetByIdAsync(ActiveId);
            if (Active == null)
            {
                return "Không tìm thấy hoạt động ";
            }
            if (Active.EndDate < Active.ActivityDate)
                return " Ngày kết thúc không thể nhỏ hơn ngày bắt đầu.";

            if (today >= Active.ActivityDate && today <= Active.EndDate)
            {
                Active.Status = Status.InProgress;
                await _activityRepository.UpdateASync(Active);
            }

            if (today > Active.EndDate)
            {
                Active.Status = Status.Finished;
                Active.IsActive = false;
                await _activityRepository.UpdateASync(Active);
            }

            return "Update Status của sự kiện thành công";
        }
        
        public async Task<string> ChangeStatusOfActivity()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var Active = (await _activityRepository.GetAllAsync()).ToList(); // ép ToList()

            if (Active == null)
            {
                return "Không tìm thấy danh sách hoạt động ";
            }
            foreach (var activity in Active)
            {
                if (activity.EndDate < activity.ActivityDate)
                    return " Ngày kết thúc không thể nhỏ hơn ngày bắt đầu.";
                    
                if (today >= activity.ActivityDate && today <= activity.EndDate && activity.Status==Status.NotStarted)
                {
                    activity.Status = Status.InProgress;
                    await _activityRepository.UpdateASync(activity);
                }
            
                if (today > activity.EndDate && activity.Status==Status.InProgress)
                {
                    activity.Status = Status.Finished;
                    activity.IsActive = false;
                    await _activityRepository.UpdateASync(activity);
                }
            }
            return "Update Status của sự kiện thành công";
        }

        public async Task<string> CheckStatusOfActive(int ActiveId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var Active = await _activityRepository.GetByIdAsync(ActiveId);
            if (Active == null)
            {
                return "Không tìm thấy hoạt động ";
            }
            if (Active.EndDate < Active.ActivityDate)
                return " Ngày kết thúc không thể nhỏ hơn ngày bắt đầu.";

            string status;

            if (today < Active.ActivityDate)
                status = "NotStarted";
            else if (today >= Active.ActivityDate && today <= Active.EndDate)
                status = "InProgress";
            else
                status = "Finished";

            return status;

        }



        public async Task<Status> GetStatusOfActive(int ActiveId)
        {
            var Active = await _activityRepository.GetByIdAsync(ActiveId);
            return Active.Status;
        }

        public async Task<string> UpdateActivityRequest(CreateActivityDTO dto, UserAccount account, int ActivityId, int ClubId)
        {
            var activity = await _activityRepository.GetByIdAsync(x => x.ActivityId == ActivityId && x.ClubId == ClubId
            && x.Status==Status.PendingLeader);
            if (activity == null)
            {
                return "Không tìm thấy đơn đăng ký";
            }
            else
            {
                activity.Title= dto.Title;
                activity.Description= dto.Description;
                activity.ActivityDate = dto.ActiveDate;
                activity.EndDate = dto.EndDate;
                activity.MainImage = dto.MainImage;
                activity.BackGround= dto.BackGround;

                await _activityRepository.UpdateASync(activity);
                return "Update thành công";
            }
        }

       
    }
}
