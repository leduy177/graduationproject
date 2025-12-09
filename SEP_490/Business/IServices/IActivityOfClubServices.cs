using Business.DTOs.ActivityOfClub;
using Business.DTOs.Registration;
using Business.Page;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IActivityOfClubServices
    {

        // Tạo Activity
        Task<string> GroupLeaderCreateNewActivity(CreateActivityDTO dto, UserAccount account, int ClubId);
        Task<string> ClubLeaderCreateNewActivityNeedApprove(CreateActivityDTO dto, UserAccount account, int ClubId);

        Task<string> ClubLeaderCreateNewActivityNotNeedApprove(CreateActivityDTO dto, UserAccount account, int ClubId);

        Task<string> UpdateActivityRequest(CreateActivityDTO dto, UserAccount account, int ActivityId, int ClubId);

        // Hoạt động đã được duyệt
        Task<PageResult<Activity>> getAllActivityApproved(string? keyword, Pagination pagination,int ClubId);

        //Hoạt động đang đợi phê duyệt 
        Task<PageResult<Activity>> getAllActivityPendingLeaderApprove(string? keyword, Pagination pagination, int ClubId);

        Task<PageResult<Activity>> getAllActivityPendingManagerApprove(string? keyword, Pagination pagination, int ClubId);

        // Hoạt động đang trong thời gian diễn ra
        Task<PageResult<Activity>> getAllActivityIsActive(string? keyword, Pagination pagination, int ClubId);

        Task<PageResult<Activity>> getAllActivityIsActiveApproveByLeader(string? keyword, Pagination pagination, int ClubId);
        Task<PageResult<Activity>> getAllActivityIsActiveApproveByManager(string? keyword, Pagination pagination, int ClubId);


        // Hoạt động đã xong
        Task<PageResult<Activity>> getAllActivityCreated(string? keyword, Pagination pagination, int ClubId);

        Task<PageResult<Activity>> getAllActivityCreatedApproveByLeader(string? keyword, Pagination pagination, int ClubId);
        Task<PageResult<Activity>> getAllActivityCreatedApproveByManager(string? keyword, Pagination pagination, int ClubId);

        // Hoạt động chưa tới ngày diễn ra
        Task<PageResult<Activity>> getAllActivityNotStart(string? keyword, Pagination pagination, int ClubId);
        Task<PageResult<Activity>> getAllActivityNotStartApproveByLeader(string? keyword, Pagination pagination, int ClubId);
        Task<PageResult<Activity>> getAllActivityNotStartApproveByManager(string? keyword, Pagination pagination, int ClubId);


        Task<PageResult<Activity>> getAllActivityPendingAndActive(string? keyword, Pagination pagination, int ClubId);

        //Hoạt động bị Reject
        Task<PageResult<Activity>> getAllActivityLeaderReject(string? keyword, Pagination pagination, int ClubId);

        Task<PageResult<Activity>> getAllActivityManagerReject(string? keyword, Pagination pagination, int ClubId);

        Task<PageResult<Activity>> getAllActivityReject(string? keyword, Pagination pagination, int ClubId);


        //Hoạt động bị Cancel
        Task<PageResult<Activity>> getAllActivityCancel(string? keyword, Pagination pagination, int ClubId);



        // Phê duyệt Activity Request
        Task<string> ApproveActivityRequestByLeader(int clubId, int activityId, UserAccount account);

        Task<string> ApproveActivityRequestByManager(int clubId, int activityId, UserAccount account);

        // Reject Activity Request

        Task<string> RejectActivityRequestByLeader(int clubId, int activityId, UserAccount account);
        Task<string> RejectActivityRequestByManager(int clubId, int activityId, UserAccount account);

        // Cancel Activity 
        Task<string> CancelActivityByLeader(int clubId, int activityId, UserAccount account);
        Task<string> CancelActivityByManager(int clubId, int activityId, UserAccount account);

        // Trạng thái của sự kiện 
        Task<Status> GetStatusOfActive(int ActiveId);
     

        // Thay đổi trạng thái của sự kiện 
        Task<string> ChangeStatusOfActivity(int regisId);
        Task<string> ChangeStatusOfActivity();
        Task<string> CheckStatusOfActive(int ActiveId);

        // Lấy Activity theo id
        Task<Activity> getActivityById(int ActivityId, int ClubId);

        // Lấy Activity theo Type 
        Task<PageResult<Activity>> getAllActivityPendingLeaderByType(string? keyword, Pagination pagination, int ClubId, int TypeId);
        Task<PageResult<Activity>> getAllActivityPendingManagerByType(string? keyword, Pagination pagination, int ClubId, int TypeId);


        Task<PageResult<Activity>> getAllActivityNotStartedByType(string? keyword, Pagination pagination, int ClubId, int TypeId);
        Task<PageResult<Activity>> getAllActivityInprogessByType(string? keyword, Pagination pagination, int ClubId, int TypeId);
        Task<PageResult<Activity>> getAllActivityFinishByType(string? keyword, Pagination pagination, int ClubId, int TypeId);

        
       

    }
}