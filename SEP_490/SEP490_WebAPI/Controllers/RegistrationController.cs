using Business.DTOs.Registration;
using Business.IServices;
using Business.Page;
using Business.Services;
using Data.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using Org.BouncyCastle.Ocsp;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationServices _registrationServices;
        private readonly UserManager<UserAccount> _userManager;
        private readonly SepV2Context _db;
        public RegistrationController(UserManager<UserAccount> userManager, IRegistrationServices registrationServices,SepV2Context db)
        {
            _registrationServices = registrationServices;
            _userManager=userManager;
            _db=db;
        }
        [HttpPost("AddInformationViewer")]
        [Authorize] // Chỉ cần đăng nhập, không yêu cầu role VIEWER
        public async Task<IActionResult> ApproveViewerInformation([FromBody] VerifyAccountDTO request)
        {
            // Lấy thông tin tài khoản đang đăng nhập (UserAccount)
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }

            var result = await _registrationServices.ApproveViewerInformation(request, user);
            return Ok(new { message = result });
        }

        [HttpPost("RegisterToClub")]
        [Authorize]
        public async Task <IActionResult> RegisterToClub([FromBody] JoinToClubDTO request )
        {
            var user= await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            var result = await _registrationServices.AddNewRegisterToJoinClub(request, user);
            return Ok(new { message = result });
        }

        [HttpPost("ApproveFormRegisToClub")]
        [Authorize]
        public async Task<IActionResult> ApproveFormRegisToClub(int regisId,int groupId, [FromServices] SepV2Context _db,
                 [FromServices] UserManager<UserAccount> _userManager)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            //  Xác thực quyền GroupLeader
            var reg = await _db.Registrations
       .AsNoTracking()
       .Where(r => r.Id == regisId)
       .Select(r => new { r.Id, r.GroupId })   // giả sử Registration có GroupId
       .FirstOrDefaultAsync();

            if (reg == null)
                return NotFound("Không tìm thấy đơn đăng ký");

            var canApprove = await _db.GroupAccounts
                  .AsNoTracking()
                  .AnyAsync(ga =>
                      ga.GroupId == reg.GroupId
                      && ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                      && ga.ClubAccount.UserAccountId == user.Id  // thuộc về user hiện tại
                      && ga.ClubAccount.IsActive == 1
                      && ga.ClubAccount.ClubPostId == 2);

            if (!canApprove)
                return Forbid("Bạn không phải leader thuộc đúng group của đơn đăng ký này");

            var result = await _registrationServices.ApproveRegisterToClubForm(regisId, user, groupId);
            return Ok(new { message = result });
        }

        [HttpPost("ApproveAllRegisterToClubForm")]
        [Authorize]
        public async Task<IActionResult> ApproveAllRegisterToClubForm(int activityId, int groupId,
       [FromServices] SepV2Context _db,
       [FromServices] UserManager<UserAccount> _userManager)
        {
            // 🧩 Lấy thông tin user hiện tại
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }

            // 🧩 Kiểm tra group có tồn tại không
            var groupExists = await _db.Groups
                .AsNoTracking()
                .AnyAsync(g => g.Id == groupId);
            if (!groupExists)
            {
                return NotFound("Không tìm thấy nhóm được chỉ định");
            }

            // 🧩 Kiểm tra quyền của user — có phải là leader của group này không
            var canApprove = await _db.GroupAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                    ga.GroupId == groupId
                    && ga.IsActive == 1
                    && ga.ClubAccount.UserAccountId == user.Id
                    && ga.ClubAccount.IsActive == 1
                    && ga.ClubAccount.ClubPostId == 2 // 2 = Group Leader
                );

            if (!canApprove)
                return Forbid("Bạn không phải leader của group này, không thể duyệt các đơn");

            // ✅ Gọi service xử lý duyệt toàn bộ
            var result = await _registrationServices.ApproveAllRegisterToClubForm(user, activityId, groupId);

            // 🧾 Trả kết quả
            return Ok(new { message = result });
        }

        [HttpPost("RejectAllRegisterToClubForm")]
        [Authorize]
        public async Task<IActionResult> RejectAllRegisterToClubForm(int activityId, int groupId,
      [FromServices] SepV2Context _db,
      [FromServices] UserManager<UserAccount> _userManager)
        {
            // 🧩 Lấy thông tin user hiện tại
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }

            // 🧩 Kiểm tra group có tồn tại không
            var groupExists = await _db.Groups
                .AsNoTracking()
                .AnyAsync(g => g.Id == groupId);
            if (!groupExists)
            {
                return NotFound("Không tìm thấy nhóm được chỉ định");
            }

            // 🧩 Kiểm tra quyền của user — có phải là leader của group này không
            var canApprove = await _db.GroupAccounts
                .AsNoTracking()
                .AnyAsync(ga =>
                    ga.GroupId == groupId
                    && ga.IsActive == 1
                    && ga.ClubAccount.UserAccountId == user.Id
                    && ga.ClubAccount.IsActive == 1
                    && ga.ClubAccount.ClubPostId == 2 // 2 = Group Leader
                );

            if (!canApprove)
                return Forbid("Bạn không phải leader của group này, không thể duyệt các đơn");

            // ✅ Gọi service xử lý duyệt toàn bộ
            var result = await _registrationServices.RejectAllRegisterToClubForm(user, activityId, groupId);

            // 🧾 Trả kết quả
            return Ok(new { message = result });
        }


        [HttpPost("ReJectFormRegisToClub")]
        [Authorize]
        public async Task<IActionResult> RejectFormRegisToClub(int regisId,int groupId,[FromServices] SepV2Context _db,
                 [FromServices] UserManager<UserAccount> _userManager)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            //  Xác thực quyền GroupLeader
            var reg = await _db.Registrations
       .AsNoTracking()
       .Where(r => r.Id == regisId)
       .Select(r => new { r.Id, r.GroupId })   // giả sử Registration có GroupId
       .FirstOrDefaultAsync();

            if (reg == null)
                return NotFound("Không tìm thấy đơn đăng ký");


            var canApprove = await _db.GroupAccounts
                  .AsNoTracking()
                  .AnyAsync(ga =>
                      ga.GroupId == reg.GroupId
                      && ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                      && ga.ClubAccount.UserAccountId == user.Id  // thuộc về user hiện tại
                      && ga.ClubAccount.IsActive == 1
                      && ga.ClubAccount.ClubPostId == 2);


            if (!canApprove)
                return Forbid("Bạn không phải leader thuộc đúng group của đơn đăng ký này");
            var result = await _registrationServices.RejectegisterToClubForm(regisId, user, groupId);
            return Ok(new { message = result });
        }
        [HttpPost("ApproveInterViewJoinToClub")]
        [Authorize]
        public async Task<IActionResult> ApproveInterViewJoinToClub(int regisId,int groupId, [FromServices] SepV2Context _db,
                 [FromServices] UserManager<UserAccount> _userManager)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }

            //  Xác thực quyền GroupLeader
            var reg = await _db.Registrations
       .AsNoTracking()
       .Where(r => r.Id == regisId)
       .Select(r => new { r.Id, r.GroupId })   // giả sử Registration có GroupId
       .FirstOrDefaultAsync();

            if (reg == null)
                return NotFound("Không tìm thấy đơn đăng ký");

            var canApprove = await _db.GroupAccounts
                  .AsNoTracking()
                  .AnyAsync(ga =>
                      ga.GroupId == reg.GroupId
                      && ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                      && ga.ClubAccount.UserAccountId == user.Id  // thuộc về user hiện tại
                      && ga.ClubAccount.IsActive == 1
                      && ga.ClubAccount.ClubPostId == 2);


            if (!canApprove)
                return Forbid("Bạn không phải leader thuộc đúng group của đơn đăng ký này");

            var result = await _registrationServices.ApproveInterview(regisId, user, groupId);
            return Ok(new { message = result });
        }
        [HttpPost("RejectInterViewJoinToClub")]
        [Authorize]
        public async Task<IActionResult> RejectInterViewJoinToClub(int regisId,int groupId, [FromServices] SepV2Context _db,
                 [FromServices] UserManager<UserAccount> _userManager)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            //  Xác thực quyền GroupLeader
            var reg = await _db.Registrations
       .AsNoTracking()
       .Where(r => r.Id == regisId)
       .Select(r => new { r.Id, r.GroupId })   // giả sử Registration có GroupId
       .FirstOrDefaultAsync();

            if (reg == null)
                return NotFound("Không tìm thấy đơn đăng ký");

            var canApprove = await _db.GroupAccounts
                  .AsNoTracking()
                  .AnyAsync(ga =>
                      ga.GroupId == reg.GroupId
                      && ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                      && ga.ClubAccount.UserAccountId == user.Id  // thuộc về user hiện tại
                      && ga.ClubAccount.IsActive == 1
                      && ga.ClubAccount.ClubPostId == 2);


            if (!canApprove)
                return Forbid("Bạn không phải leader thuộc đúng group của đơn đăng ký này");
            var result = await _registrationServices.Rejectnterview(regisId, user, groupId);
            return Ok(new { message = result });
        }
        [HttpPost("ApproveToBecomeMemberClub")]
        [Authorize]
        public async Task<IActionResult> ApproveToBecomeMemberClub(int regisId,int clubaccountId,int groupId, [FromServices] SepV2Context _db,
                 [FromServices] UserManager<UserAccount> _userManager)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            //  Xác thực quyền GroupLeader
            var reg = await _db.Registrations
       .AsNoTracking()
       .Where(r => r.Id == regisId)
       .Select(r => new { r.Id, r.GroupId })   // giả sử Registration có GroupId
       .FirstOrDefaultAsync();

            if (reg == null)
                return NotFound("Không tìm thấy đơn đăng ký");

            var canApprove = await _db.GroupAccounts
                  .AsNoTracking()
                  .AnyAsync(ga =>
                      ga.GroupId == reg.GroupId
                      && ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                      && ga.ClubAccount.UserAccountId == user.Id  // thuộc về user hiện tại
                      && ga.ClubAccount.IsActive == 1
                      && ga.ClubAccount.ClubPostId == 2);


            if (!canApprove)
                return Forbid("Bạn không phải leader thuộc đúng group của đơn đăng ký này");
            var result = await _registrationServices.ApproveToBecomeMember(regisId, clubaccountId, user, groupId);
            return Ok(new { message = result });
        }
        [HttpPost("RejectToBecomeMemberClub")]
        [Authorize]
        public async Task<IActionResult> RejectToBecomeMemberClub(int regisId, int clubaccountId,int groupId, [FromServices] SepV2Context _db,
                 [FromServices] UserManager<UserAccount> _userManager)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            //  Xác thực quyền GroupLeader
            var reg = await _db.Registrations
       .AsNoTracking()
       .Where(r => r.Id == regisId)
       .Select(r => new { r.Id, r.GroupId })   // giả sử Registration có GroupId
       .FirstOrDefaultAsync();

            if (reg == null)
                return NotFound("Không tìm thấy đơn đăng ký");

            var canApprove = await _db.GroupAccounts
                  .AsNoTracking()
                  .AnyAsync(ga =>
                      ga.GroupId == reg.GroupId
                      && ga.IsActive == 1                         // (nếu bạn muốn yêu cầu GroupAccount đang active)
                      && ga.ClubAccount.UserAccountId == user.Id  // thuộc về user hiện tại
                      && ga.ClubAccount.IsActive == 1
                      && ga.ClubAccount.ClubPostId == 2);


            if (!canApprove)
                return Forbid("Bạn không phải leader thuộc đúng group của đơn đăng ký này");
            var result = await _registrationServices.RejectToBecomeMember(regisId, clubaccountId, user, groupId);
            return Ok(new { message = result });
        }

        [HttpPost("CreateNewClubForm")]
        [Authorize]
        public async Task<IActionResult> CreateNewClubForm([FromBody] CreateNewClubDTO request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            var result = await _registrationServices.CreateNewClub(request, user);
            return Ok(new { message = result });
        }
        [HttpPost("ApproveCreateNewClubForm")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> ApproveCreateNewClubForm(int regisId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            var result = await _registrationServices.ApproveCreateNewClubForm(regisId, user);
            return Ok(new { message = result });
        }
        [HttpPost("RejectCreateNewClubForm")]
        [Authorize(Roles = "STAFF")]
        public async Task<IActionResult> RejectCreateNewClubForm(int regisId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            var result = await _registrationServices.RejectCreateNewClubForm(regisId, user);
            return Ok(new { message = result });
        }

        [HttpGet("GetAllRegistration")]
        public async Task<IActionResult> GetAllRegis(string? keyword, [FromQuery] Pagination pagination)
        {
            return Ok(await _registrationServices.GetAll(keyword,pagination));
        }


        [HttpGet("GetRegisbyTypeId/{id}")]
        public async Task<IActionResult> GetRegisbyTypeId([FromRoute] int id)
        {
            return Ok(await _registrationServices.GetByType(id));
        }

        [HttpGet("GetRegisbyTypeIdAndStatus/{typeid}/{status}")]
        public async Task<IActionResult> GetRegisbyTypeIdAndStatus([FromRoute] int typeid, [FromRoute] int status)
        {
            return Ok(await _registrationServices.GetByTypeAndStatus(typeid,status));
        }
        [HttpGet("getAllRegistrationInActivity/{activityId}")]
        public async Task<IActionResult> GetRegisbyTypeIdAndStatus([FromRoute] int activityId, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
        {
            return Ok(await _registrationServices.getAllRegistrationInActivity(keyword, pagination,activityId));
        }
        [HttpGet("getStatusOfRegister/{regisId}")]
        [Authorize]
        public async Task<IActionResult> GetRegisbyTypeIdAndStatus(int regisId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            return Ok(await _registrationServices.getStatusOfRegister(regisId,user.Id));
        }
        

             [HttpGet("getStatusOfAllRegister")]
        [Authorize]
        public async Task<IActionResult> getStatusOfAllRegister()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }
            return Ok(await _registrationServices.getStatusOfAllRegister( user.Id));
        }

        [HttpGet("getAllRegistrationInActivity/{regisId}")]
        public async Task<IActionResult> getAllRegistrationInActivity(int activity, [FromQuery] string? keyword, [FromQuery] Pagination pagination)
        {
            return Ok(await _registrationServices.getAllRegistrationInActivity(keyword,pagination, activity));
        }

    }
}
