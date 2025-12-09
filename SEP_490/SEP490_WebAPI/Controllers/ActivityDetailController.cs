using Business.DTOs.ActivityOfClub;
using Business.IServices;
using Business.Page;
using Data.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Models;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityDetailController : ControllerBase
    {
        private readonly IActiveDetailOfClubServices _service;
        private readonly UserManager<UserAccount> _userManager;
        private readonly SepV2Context _db;

        public ActivityDetailController(
            UserManager<UserAccount> userManager,
            IActiveDetailOfClubServices activityServices,
            SepV2Context db)
        {
            _service = activityServices;
            _userManager = userManager;
            _db = db;
        }
        [HttpPost("GroupLeaderCreate")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> GroupLeaderCreateNewActivityDetail([FromBody] CreateActivityDetailDTO dto, int activityId)
        {
             var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                     ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                    && ga.UserAccountId == account.Id  // thuộc về user hiện tại               
                    && ga.ClubPostId == 2);

            if (!canApprove)
                return Forbid("Bạn không phải leader của Group này ");

            var result = await _service.GroupLeaderCreateNewActivityDetail(dto, account, activityId);
            return Ok(result);
        }

        [HttpPost("ClubLeaderCreateNeedApprove")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> ClubLeaderCreateNewActivityDetail([FromBody] CreateActivityDetailDTO dto, int activityId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                     ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                    && ga.UserAccountId == account.Id  // thuộc về user hiện tại               
                    && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");

            var result = await _service.ClubLeaderCreateNewActivityDetailNeedApprove(dto, account, activityId);
            return Ok(result);
        }
        [HttpPost("ClubLeaderCreate-Not-NeedApprove")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> ClubLeaderCreateNewActivityDetailNotNedd([FromBody] CreateActivityDetailDTO dto, int activityId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var canApprove = await _db.ClubAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                     ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                    && ga.UserAccountId == account.Id  // thuộc về user hiện tại               
                    && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");
            var result = await _service.ClubLeaderCreateNewActivityDetailNotNeedApprove(dto, account, activityId);
            return Ok(result);
        }

        [HttpPut("Update")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> UpdateActivityDetailRequest([FromBody] CreateActivityDetailDTO dto, int detailId, int activityId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var result = await _service.UpdateActivityDetailRequest(dto, account, detailId, activityId);
            return Ok(result);
        }

        // ================= GET BY ID =================
        [HttpGet("GetActivityDetailById")]
        [Authorize]
        public async Task<IActionResult> GetActivityDetailById(int detailId)
        {
            var result = await _service.getActivityDetailByDetailId(detailId);
            if (result == null)
                return NotFound("ActivityDetail not found");
            return Ok(result);
        }
        [HttpGet("GetAllActivityDetail")]
        [Authorize]
        public async Task<IActionResult> GetAllActivityDetailByActivityId(string? keyword, [FromQuery] Pagination pagination,int activityId)
        {
            var result = await _service.getAllActivityDetailByActivityId(keyword,pagination ,activityId);
            if (result == null)
                return NotFound("ActivityDetail not found");
            return Ok(result);
        }

        // ================= STATUS CONTROL =================

        [HttpGet("Status/{detailId}")]
        [Authorize]
        public async Task<IActionResult> GetStatusOfActivityDetail(int detailId)
        {
            var status = await _service.GetStatusOfActivityDetail(detailId);
            return Ok(status);
        }

        [HttpPut("ChangeStatus/{detailId}")]
        [Authorize]
        public async Task<IActionResult> ChangeStatusOfActivityDetail(int detailId)
        {
            var result = await _service.ChangeStatusOfActivityDetail(detailId);
            return Ok(result);
        }

        [HttpPut("ChangeStatusBatch")]
        [Authorize]
        public async Task<IActionResult> ChangeStatusOfActivityDetailBatch()
        {
            var result = await _service.ChangeStatusOfActivityDetail();
            return Ok(result);
        }

        [HttpGet("CheckStatus/{detailId}")]
        [Authorize]
        public async Task<IActionResult> CheckStatusOfActivityDetail(int detailId)
        {
            var result = await _service.CheckStatusOfActivityDetail(detailId);
            return Ok(result);
        }

        // ================= APPROVE / REJECT / CANCEL =================

        [HttpPut("Approve/Leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> ApproveByLeader(int activityId, int detailId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                     ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                    && ga.UserAccountId == account.Id  // thuộc về user hiện tại               
                    && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");

            var result = await _service.ApproveActivityDetailRequestByLeader(activityId, detailId, account);
            return Ok(result);
        }

        [HttpPut("Approve/Manager")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> ApproveByManager(int activityId, int detailId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var result = await _service.ApproveActivityDetailRequestByManager(activityId, detailId, account);
            return Ok(result);
        }

        [HttpPut("Reject/Leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> RejectByLeader(int activityId, int detailId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                     ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                    && ga.UserAccountId == account.Id  // thuộc về user hiện tại               
                    && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");

            var result = await _service.RejectActivityDetailRequestByLeader(activityId, detailId, account);
            return Ok(result);
        }

        [HttpPut("Reject/Manager")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> RejectByManager(int activityId, int detailId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var result = await _service.RejectActivityDetailRequestByManager(activityId, detailId, account);
            return Ok(result);
        }

        [HttpPut("Cancel/Leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> CancelByLeader(int activityId, int detailId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
              .AsNoTracking()
              .AnyAsync(ga =>
                   ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                  && ga.UserAccountId == account.Id  // thuộc về user hiện tại               
                  && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");

            var result = await _service.CancelActivityDetailByLeader(activityId, detailId, account);
            return Ok(result);
        }

        [HttpPut("Cancel/Manager")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> CancelByManager(int activityId, int detailId)
        {
            var account = await _userManager.GetUserAsync(User);
            if (account == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var result = await _service.CancelActivityDetailByManager(activityId, detailId, account);
            return Ok(result);
        }

        // ================= LISTS =================

        [HttpGet("Approved")]
        [Authorize]
        public async Task<IActionResult> GetAllApproved(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailApproved(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("PendingLeader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> GetAllPendingLeader(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailPendingLeaderApprove(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("PendingManager")]
        [Authorize]
        public async Task<IActionResult> GetAllPendingManager(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailPendingManagerApprove(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("Active")]
        [Authorize]
        public async Task<IActionResult> GetAllActive(string? keyword, [FromQuery] Pagination pagination)
        {
            var result = await _service.getAllActivityDetailIsActive(keyword, pagination);
            return Ok(result);
        }

        [HttpGet("ActiveByActivity")]
        [Authorize]
        public async Task<IActionResult> GetAllActiveByActivity(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailIsActiveByActivity(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("Finished")]
        [Authorize]
        public async Task<IActionResult> GetAllFinished(string? keyword, [FromQuery] Pagination pagination)
        {
            var result = await _service.getAllActivityDetailFinished(keyword, pagination);
            return Ok(result);
        }

        [HttpGet("NotStart")]
        [Authorize]
        public async Task<IActionResult> GetAllNotStart(string? keyword, [FromQuery] Pagination pagination)
        {
            var result = await _service.getAllActivityDetailNotStart(keyword, pagination);
            return Ok(result);
        }

        [HttpGet("NotStartByActivity")]
        [Authorize]
        public async Task<IActionResult> GetAllNotStartByActivity(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailNotStartByActivity(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("Reject/Leader")]
        [Authorize]
        public async Task<IActionResult> GetAllLeaderReject(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailLeaderReject(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("Reject/Manager")]
        [Authorize]
        public async Task<IActionResult> GetAllManagerReject(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailManagerReject(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("Reject")]
        [Authorize]
        public async Task<IActionResult> GetAllReject(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailReject(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("Cancel")]
        [Authorize]
        public async Task<IActionResult> GetAllCancel(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailCancel(keyword, pagination, activityId);
            return Ok(result);
        }

        // ================= ADDITIONAL CONTROLLERS =================

        [HttpGet("FinishedByActivity")]
        [Authorize]
        public async Task<IActionResult> GetAllFinishedByActivity(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailCreatedByActivity(keyword, pagination, activityId);
            return Ok(result);
        }

        [HttpGet("PendingAndActiveByActivity")]
        [Authorize]
        public async Task<IActionResult> GetAllPendingAndActiveByActivity(string? keyword, [FromQuery] Pagination pagination, int activityId)
        {
            var result = await _service.getAllActivityDetailPendingAndActiveByActivity(keyword, pagination, activityId);
            return Ok(result);
        }
    }
}
