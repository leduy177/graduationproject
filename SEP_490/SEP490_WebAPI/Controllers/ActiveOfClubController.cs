using Business.DTOs.ActivityOfClub;
using Business.IServices;
using Business.Page;
using Data.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Models;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActiveOfClubController : ControllerBase
    {
        private readonly IActivityOfClubServices _services;
        private readonly UserManager<UserAccount> _userManager;
        private readonly SepV2Context _db;

        public ActiveOfClubController(
            UserManager<UserAccount> userManager,
            IActivityOfClubServices activityServices,
            SepV2Context db)
        {
            _services = activityServices;
            _userManager = userManager;
            _db = db;
        }

        // ========================= STATUS (common) =========================
        [HttpGet("StatusOfClubActivity/{id}")]
        [Authorize]
        public async Task<IActionResult> StatusOfClubActivity([FromRoute] int id)
            => Ok(await _services.CheckStatusOfActive(id));

        [HttpPost("ChangeStatusOfActive/{id}")]
        [Authorize]
        public async Task<IActionResult> ChangeStatusOfActive([FromRoute] int id)
            => Ok(await _services.ChangeStatusOfActivity(id));

        // Optional: trigger re-check all (nếu service của bạn có hàm không tham số)
        [HttpPost("ChangeStatusOfActive")]
        [Authorize]
        public async Task<IActionResult> ChangeStatusOfActiveAll()
            => Ok(await _services.ChangeStatusOfActivity());

        [HttpGet("{activityId}/Status")]
        [Authorize]
        public async Task<IActionResult> GetStatus([FromRoute] int activityId)
            => Ok(await _services.GetStatusOfActive(activityId));

        // ========================= CREATE / UPDATE =========================
       

        // Endpoint mới: GroupLeader tạo Activity
        [HttpPost("{clubId}/activities/create-by-group-leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> GroupLeaderCreateActivity([FromRoute] int clubId, [FromBody] CreateActivityDTO dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                     ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                    && ga.UserAccountId == user.Id  // thuộc về user hiện tại               
                    && ga.ClubPostId == 2);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");

            var result = await _services.GroupLeaderCreateNewActivity(dto, user, clubId);
            return Ok(result);
        }

        // Endpoint mới: ClubLeader tạo Activity
        [HttpPost("{clubId}/activities/create-by-club-leader-Need-Approve")]

        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> ClubLeaderCreateActivity([FromRoute] int clubId, [FromBody] CreateActivityDTO dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                 .AsNoTracking()
                 .AnyAsync(ga =>
                      ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                     && ga.UserAccountId == user.Id  // thuộc về user hiện tại               
                     && ga.ClubPostId == 1);

            if (canApprove == null)
                return Forbid("Bạn không phải leader của club này ");


            var result = await _services.ClubLeaderCreateNewActivityNeedApprove(dto, user, clubId);
            return Ok(result);
        }
        // Endpoint mới: ClubLeader tạo Activity
        [HttpPost("{clubId}/activities/create-by-club-leader-Not-Need-Approve")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> ClubLeaderCreateActivityNotNeed([FromRoute] int clubId, [FromBody] CreateActivityDTO dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                 .AsNoTracking()
                 .AnyAsync(ga =>
                      ga.IsActive == 1                // (nếu bạn muốn yêu cầu GroupAccount đang active)
                     && ga.UserAccountId == user.Id  // thuộc về user hiện tại               
                     && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");


            var result = await _services.ClubLeaderCreateNewActivityNotNeedApprove(dto, user, clubId);
            return Ok(result);
        }

        // Cập nhật yêu cầu Activity chỉ có những role là member mới có thể làm được 
        [HttpPut("{clubId}/activities/{activityId}")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> UpdateActivity([FromRoute] int clubId, [FromRoute] int activityId, [FromBody] CreateActivityDTO dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var result = await _services.UpdateActivityRequest(dto, user, activityId, clubId);
            return Ok(result);
        }

        // ========================= GET LIST (mới: có keyword + pagination) =========================
        [HttpGet("{clubId}/activities/approved")]
        public async Task<IActionResult> GetAllApproved([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityApproved(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/pending-leader")]
        public async Task<IActionResult> GetAllPendingLeader([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityPendingLeaderApprove(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/pending-manager")]
        public async Task<IActionResult> GetAllPendingManager([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityPendingManagerApprove(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/active")]
        public async Task<IActionResult> GetAllIsActive([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityIsActive(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/finished")]
        public async Task<IActionResult> GetAllFinished([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityCreated(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/not-start")]
        public async Task<IActionResult> GetAllNotStart([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityNotStart(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/pending-and-active/v2")]
        public async Task<IActionResult> GetAllPendingAndActive([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityPendingAndActive(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/reject/leader")]
        public async Task<IActionResult> GetAllLeaderReject([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityLeaderReject(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/reject/manager")]
        public async Task<IActionResult> GetAllManagerReject([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityManagerReject(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/reject")]
        public async Task<IActionResult> GetAllReject([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityReject(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/cancel")]
        public async Task<IActionResult> GetAllCancel([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityCancel(keyword, pagination, clubId));

        // ========================= APPROVED BY LEADER/MANAGER =========================
        [HttpGet("{clubId}/activities/active/approved-by-leader")]
        public async Task<IActionResult> GetAllActiveApprovedByLeader([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityIsActiveApproveByLeader(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/active/approved-by-manager")]
        public async Task<IActionResult> GetAllActiveApprovedByManager([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityIsActiveApproveByManager(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/finished/approved-by-leader")]
        public async Task<IActionResult> GetAllFinishedApprovedByLeader([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityCreatedApproveByLeader(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/finished/approved-by-manager")]
        public async Task<IActionResult> GetAllFinishedApprovedByManager([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityCreatedApproveByManager(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/not-start/approved-by-leader")]
        public async Task<IActionResult> GetAllNotStartApprovedByLeader([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityNotStartApproveByLeader(keyword, pagination, clubId));

        [HttpGet("{clubId}/activities/not-start/approved-by-manager")]
        public async Task<IActionResult> GetAllNotStartApprovedByManager([FromRoute] int clubId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityNotStartApproveByManager(keyword, pagination, clubId));

        // ========================= BY TYPE =========================
        [HttpGet("{clubId}/activities/type/{typeId}/pending-leader")]
        public async Task<IActionResult> GetPendingLeaderByType([FromRoute] int clubId, [FromRoute] int typeId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityPendingLeaderByType(keyword, pagination, clubId, typeId));

        [HttpGet("{clubId}/activities/type/{typeId}/pending-manager")]
        public async Task<IActionResult> GetPendingManagerByType([FromRoute] int clubId, [FromRoute] int typeId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityPendingManagerByType(keyword, pagination, clubId, typeId));

        [HttpGet("{clubId}/activities/type/{typeId}/not-started")]
        public async Task<IActionResult> GetNotStartedByType([FromRoute] int clubId, [FromRoute] int typeId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityNotStartedByType(keyword, pagination, clubId, typeId));

        [HttpGet("{clubId}/activities/type/{typeId}/in-progress")]
        public async Task<IActionResult> GetInProgressByType([FromRoute] int clubId, [FromRoute] int typeId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityInprogessByType(keyword, pagination, clubId, typeId));

        [HttpGet("{clubId}/activities/type/{typeId}/finished")]
        public async Task<IActionResult> GetFinishedByType([FromRoute] int clubId, [FromRoute] int typeId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
            => Ok(await _services.getAllActivityFinishByType(keyword, pagination, clubId, typeId));

        // ========================= GET BY ID =========================
        [HttpGet("{clubId}/activities/{activityId}")]
        public async Task<IActionResult> GetActivityById([FromRoute] int clubId, [FromRoute] int activityId)
            => Ok(await _services.getActivityById(activityId, clubId));

        // ========================= APPROVE / REJECT / CANCEL =========================
        [HttpPut("{clubId}/activities/{activityId}/approve/leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> ApproveByLeader([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                 .AsNoTracking()
                 .AnyAsync(ga =>
                      ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                     && ga.UserAccountId == user.Id  // thuộc về user hiện tại               
                     && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");
            return Ok(await _services.ApproveActivityRequestByLeader(clubId, activityId, user));
        }

        [HttpPut("{clubId}/activities/{activityId}/approve/manager")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> ApproveByManager([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");
            return Ok(await _services.ApproveActivityRequestByManager(clubId, activityId, user));
        }

        [HttpPut("{clubId}/activities/{activityId}/reject/leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> RejectByLeader([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");

            var canApprove = await _db.ClubAccounts
                 .AsNoTracking()
                 .AnyAsync(ga =>
                      ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                     && ga.UserAccountId == user.Id  // thuộc về user hiện tại               
                     && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");

            return Ok(await _services.RejectActivityRequestByLeader(clubId, activityId, user));
        }

        [HttpPut("{clubId}/activities/{activityId}/reject/manager")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> RejectByManager([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");
            return Ok(await _services.RejectActivityRequestByManager(clubId, activityId, user));
        }

        [HttpPut("{clubId}/activities/{activityId}/cancel/leader")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> CancelByLeader([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var canApprove = await _db.ClubAccounts
                 .AsNoTracking()
                 .AnyAsync(ga =>
                      ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                     && ga.UserAccountId == user.Id  // thuộc về user hiện tại               
                     && ga.ClubPostId == 1);

            if (!canApprove)
                return Forbid("Bạn không phải leader của club này ");
            return Ok(await _services.CancelActivityByLeader(clubId, activityId, user));
        }

        [HttpPut("{clubId}/activities/{activityId}/cancel/manager")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> CancelByManager([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");
            return Ok(await _services.CancelActivityByManager(clubId, activityId, user));
        }

        // ========================= v1 APPROVE/REJECT (giữ tương thích) =========================
        [HttpPost("{clubId}/activities/{activityId}/approve")]
        [Authorize]
        public async Task<IActionResult> ApproveActivity([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");
            // Nếu vẫn còn dùng service v1:
            var result = await _services.ApproveActivityRequestByLeader(clubId, activityId, user);
            return Ok(result);
        }

        [HttpPost("{clubId}/activities/{activityId}/reject")]
        [Authorize]
        public async Task<IActionResult> RejectActivity([FromRoute] int clubId, [FromRoute] int activityId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized("Không xác định được người dùng hiện tại");
            var result = await _services.RejectActivityRequestByLeader(clubId, activityId, user);
            return Ok(result);
        }

       


    }
}
