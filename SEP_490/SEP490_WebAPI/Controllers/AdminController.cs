using Business.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Model.Models;
using Data.Data;
using Business.DTOs.UserAccount;
using Microsoft.EntityFrameworkCore;


namespace SEP490_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ADMIN")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<UserAccount> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager; // <-- dùng IdentityRole<int>
        private readonly SepV2Context _context;

        public AdminController(
            UserManager<UserAccount> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            SepV2Context context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        /// <summary>
        /// Gán 1 role cho user. Nếu role CHƯA tồn tại sẽ tự động tạo mới.
        /// Mặc định xóa hết role hiện có của user rồi mới gán role mới (giống code cũ của bạn).
        /// </summary>
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Role))
                return BadRequest("Thiếu UserName hoặc Role.");

            // Tìm user: nếu bạn dùng email làm username thì FindByNameAsync vẫn OK,
            // có thể fallback theo email để chắc ăn.
            var user = await _userManager.FindByNameAsync(dto.UserName)
                       ?? await _userManager.FindByEmailAsync(dto.UserName);
            if (user == null)
                return NotFound($"User '{dto.UserName}' không tìm thấy, vui lòng nhập lại.");

            // Tự động tạo role nếu chưa tồn tại
            if (!await _roleManager.RoleExistsAsync(dto.Role))
            {
                var createRole = await _roleManager.CreateAsync(new IdentityRole<int>(dto.Role));
                if (!createRole.Succeeded)
                {
                    var errs = string.Join("; ", createRole.Errors.Select(e => e.Description));
                    return BadRequest($"Không thể tạo role '{dto.Role}': {errs}");
                }
            }

            // Xóa role cũ -> gán role mới (giữ hành vi cũ)
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Count > 0)
            {
                var remove = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!remove.Succeeded)
                {
                    var errs = string.Join("; ", remove.Errors.Select(e => e.Description));
                    return BadRequest($"Không thể gỡ role cũ: {errs}");
                }
            }

            var add = await _userManager.AddToRoleAsync(user, dto.Role);
            if (!add.Succeeded)
            {
                var errs = string.Join("; ", add.Errors.Select(e => e.Description));
                return BadRequest($"Gán role thất bại: {errs}");
            }

            return Ok($"User '{user.Email}' đã được cấp role: '{dto.Role}'.");
        }

        /// <summary>
        /// Khóa tài khoản (vô hiệu hóa đăng nhập).
        /// </summary>
        [HttpPost("disable-account")]
        public async Task<IActionResult> DisableAccount([FromBody] DisableAccountDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.UserName))
                return BadRequest("Thiếu UserName.");

            var user = await _userManager.FindByNameAsync(dto.UserName)
                       ?? await _userManager.FindByEmailAsync(dto.UserName);
            if (user == null)
                return NotFound($"User '{dto.UserName}' không tìm thấy, vui lòng nhập lại.");

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            return Ok($"User '{user.Email}' đã bị khóa.");
        }

        /// <summary>
        /// Mở khóa tài khoản (cho phép đăng nhập lại).
        /// </summary>
        [HttpPost("enable-account")]
        public async Task<IActionResult> EnableAccount([FromBody] DisableAccountDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.UserName))
                return BadRequest("Thiếu UserName.");

            var user = await _userManager.FindByNameAsync(dto.UserName)
                       ?? await _userManager.FindByEmailAsync(dto.UserName);
            if (user == null)
                return NotFound($"User '{dto.UserName}' không tìm thấy, vui lòng nhập lại.");

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.SetLockoutEnabledAsync(user, false);

            return Ok($"User '{user.Email}' đã được mở khóa.");
        }
        /// <summary>
        /// Lấy danh sách toàn bộ UserAccount (chỉ Admin mới được xem).
        /// </summary>
        [HttpGet("get-all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var now = DateTimeOffset.UtcNow;

            var users = await _userManager.Users.ToListAsync();

            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "NO ROLE";

                result.Add(new
                {
                    user.Id,
                    user.FullName,
                    user.UserName,
                    user.Email,
                    IsLockedOut = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > now,
                    Role = role
                });
            }

            return Ok(result);
        }

        [HttpGet("get-all-roles")]
        public IActionResult GetAllRoles()
        {
            var roles = _roleManager.Roles
                .Select(r => r.Name)
                .ToList();

            return Ok(roles);
        }

    }
}
