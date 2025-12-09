using Business.DTOs.ActivityOfClub;
using Business.Page;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IActiveDetailOfClubServices
    {
        //Activity Detail
        /* Task<string> CreateNewActivityDetail(CreateActivityDetailDTO dto, UserAccount account, int ActivityId, int ClubId);
         Task<IEnumerable<ActivityDetail>> getAllActivityDetaiPendingApprove(int ActivityId);
         Task<IEnumerable<ActivityDetail>> getAllActivityDetaiIsActive(int ActivityId);
         Task<IEnumerable<ActivityDetail>> getAllActivityDetaiRejected(int ActivityId);

         Task<ActivityDetail> getActivityDetailById(int id, int ActivityId);
         Task<string> ApproveActivityDetailRequest(int activityId, UserAccount account, int activitiDetailId);
         Task<string> RejectActivityDetailRequest(int activityId, UserAccount account, int activitiDetailId);*/


        Task<string> GroupLeaderCreateNewActivityDetail(CreateActivityDetailDTO dto, UserAccount account, int activityId);
        Task<string> ClubLeaderCreateNewActivityDetailNeedApprove(CreateActivityDetailDTO dto, UserAccount account,  int activityId);
        Task<string> ClubLeaderCreateNewActivityDetailNotNeedApprove(CreateActivityDetailDTO dto, UserAccount account, int activityId);
        Task<string> UpdateActivityDetailRequest(CreateActivityDetailDTO dto, UserAccount account, int detailId, int activityId);

        // ====== LISTS (Approved / Pending / Running / Finished / NotStart / Cancel / Reject …) ======

        
        Task<PageResult<ActivityDetail>> getAllActivityDetailApproved(string? keyword, Pagination pagination,int activityId);

        Task<PageResult<ActivityDetail>> getAllActivityDetailPendingLeaderApprove(string? keyword, Pagination pagination, int activityId);
        Task<PageResult<ActivityDetail>> getAllActivityDetailPendingManagerApprove(string? keyword, Pagination pagination,  int activityId);

        Task<PageResult<ActivityDetail>> getAllActivityDetailIsActiveByActivity(string? keyword, Pagination pagination, int activityId);
        Task<PageResult<ActivityDetail>> getAllActivityDetailIsActive(string? keyword, Pagination pagination);
        Task<PageResult<ActivityDetail>> getAllActivityDetailFinished(string? keyword, Pagination pagination);
        Task<PageResult<ActivityDetail>> getAllActivityDetailNotStart(string? keyword, Pagination pagination);
        Task<PageResult<ActivityDetail>> getAllActivityDetailCreatedByActivity(string? keyword, Pagination pagination,int activityId);
        Task<PageResult<ActivityDetail>> getAllActivityDetailNotStartByActivity(string? keyword, Pagination pagination, int activityId);

        Task<PageResult<ActivityDetail>> getAllActivityDetailPendingAndActiveByActivity(string? keyword, Pagination pagination, int activityId);

        Task<PageResult<ActivityDetail>> getAllActivityDetailLeaderReject(string? keyword, Pagination pagination, int activityId);
        Task<PageResult<ActivityDetail>> getAllActivityDetailManagerReject(string? keyword, Pagination pagination, int activityId);
        Task<PageResult<ActivityDetail>> getAllActivityDetailReject(string? keyword, Pagination pagination,  int activityId);

        Task<PageResult<ActivityDetail>> getAllActivityDetailCancel(string? keyword, Pagination pagination, int activityId);

        // ====== APPROVE / REJECT / CANCEL ======
        Task<string> ApproveActivityDetailRequestByLeader(int activityId, int detailId, UserAccount account);
        Task<string> ApproveActivityDetailRequestByManager( int activityId, int detailId, UserAccount account);

        Task<string> RejectActivityDetailRequestByLeader(int activityId, int detailId, UserAccount account);
        Task<string> RejectActivityDetailRequestByManager( int activityId, int detailId, UserAccount account);

        Task<string> CancelActivityDetailByLeader(int activityId, int detailId, UserAccount account);
        Task<string> CancelActivityDetailByManager( int activityId, int detailId, UserAccount account);

        // ====== STATUS ======
        Task<Status> GetStatusOfActivityDetail(int detailId);

        Task<string> ChangeStatusOfActivityDetail(int detailId);
        Task<string> ChangeStatusOfActivityDetail(); // chạy batch nếu cần
        Task<string> CheckStatusOfActivityDetail(int detailId);

        // ====== GET BY ID ======
        Task<ActivityDetail> getActivityDetailByDetailId(int detailId);

        Task<PageResult<ActivityDetail>> getAllActivityDetailByActivityId(string? key, Pagination pagination,  int activityId);

       
    }
}
