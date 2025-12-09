using Business.DTOs.ActivityOfClub;
using Business.DTOs.AssignTask;
using Business.IServices;
using Data.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using System.Text.RegularExpressions;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignTaskByClubLeaderController : ControllerBase
    {
        private readonly IAssignTaskByClubLeader _service;
        private readonly UserManager<UserAccount> _userManager;
        private readonly SepV2Context _db;

        public AssignTaskByClubLeaderController(
            UserManager<UserAccount> userManager,
            IAssignTaskByClubLeader activityServices,
            SepV2Context db)
        {
            _service = activityServices;
            _userManager = userManager;
            _db = db;
        }
       

        [HttpPost("AssignTaskToGroup")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> AssignTaskToGroup(int detailId, int groupId, [FromBody] AssignTaskToGroupDTO dto)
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

            var result = await _service.AssignTaskToGroup(dto, user, detailId, groupId);
            return Ok(result);
        }
        [HttpPost("AssignTaskToMember")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> AssignTaskToMember(int detailId, int clubAccountId, [FromBody] AssignTaskToGroupDTO dto)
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

            var result = await _service.AssignTaskToMember(dto, user, detailId, clubAccountId);
            return Ok(result);
        }
        [HttpPut("CancleTask")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> AssignTaskToMember(int GroupActionId)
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

            var result = await _service.Cancel(user,GroupActionId);
            return Ok(result);
        }
        [HttpPost("UpdateTask")]
        [Authorize(Roles = "MEMBER")]
        public async Task<IActionResult> UpdateTaskToGroup(int detailId, int groupId, [FromBody] AssignTaskToGroupDTO dto)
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

            var result = await _service.UpdateTaskToGroup(dto, user,detailId,groupId);
            return Ok(result);
        }
    }
}
