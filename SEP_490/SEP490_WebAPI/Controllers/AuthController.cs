using Business.DTOs;
using Business.IServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Model.Models;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string SessionJwtCookieName = "X-Auth-Token";

    private readonly UserManager<UserAccount> _userManager;
    private readonly SignInManager<UserAccount> _signInManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<UserAccount> userManager,
        SignInManager<UserAccount> signInManager,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    // ===========================================================
    // ===================== LOGIN ===============================
    // ===========================================================
    [HttpPost("login")]
    public async Task<IActionResult> Login(
    [FromBody] LoginDTO model,
    [FromServices] Data.Data.SepV2Context _context,
    [FromServices] IEmailSender emailSender)
    {
        if (string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.Password))
            return BadRequest(new { message = "Vui lòng nhập đầy đủ thông tin." });

        // ====================== 1️⃣ THỬ LOGIN BẰNG USERACCOUNT ======================
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.UserName == model.UserName || u.StudentCode == model.UserName);

        if (user != null)
        {
            if (!user.IsActive)
                return StatusCode(423, new { message = "Tài khoản chưa được kích hoạt hoặc bị khoá." });

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                return Unauthorized(new { message = "Sai mã sinh viên hoặc mật khẩu." });

            var token = await _jwtTokenGenerator.GenerateToken(user);
            return Ok(new { token, username = user.UserName, studentCode = user.StudentCode });
        }

        // ====================== 2️⃣ NẾU KHÔNG CÓ USERACCOUNT → THỬ CLUBACCOUNT ======================
        var clubAccount = await _context.ClubAccounts
            .Include(ca => ca.UserAccount)
            .Include(ca => ca.Club)
            .FirstOrDefaultAsync(ca => ca.AccountName == model.UserName && ca.IsActive == 1);

        if (clubAccount == null)
            return Unauthorized(new { message = "Không tìm thấy tài khoản hợp lệ." });

        var clubUser = clubAccount.UserAccount;
        if (clubUser == null)
            return Unauthorized(new { message = "Không tìm thấy thông tin người dùng tương ứng." });

        if (!clubUser.IsActive)
            return StatusCode(423, new { message = "Tài khoản chưa được kích hoạt hoặc bị khoá." });



        // ====================== 4️⃣ KIỂM TRA MẬT KHẨU CHO CLUBACCOUNT ======================
        var clubResult = await _signInManager.CheckPasswordSignInAsync(clubUser, model.Password, false);
        if (!clubResult.Succeeded)
            return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu." });

        // ====================== 5️⃣ THÀNH CÔNG → SINH TOKEN ======================
        var clubToken = await _jwtTokenGenerator.GenerateToken(clubUser);
        return Ok(new
        {
            token = clubToken,
            username = clubAccount.AccountName,
            clubName = clubAccount.Club?.Name,
            fullName = clubUser.FullName,
            email = clubUser.Email
        });
    }


    // ===========================================================
    // ===================== GOOGLE LOGIN ========================
    // ===========================================================
    [HttpGet("oauth/google")]
    [AllowAnonymous]
    public IActionResult OAuthGoogle([FromQuery] string? redirectUri = null)
    {
        var props = new AuthenticationProperties
        {
            RedirectUri = Url.Action(nameof(OAuthGoogleCallback), "Auth", new { redirectUri })
        };
        return Challenge(props, "Google");
    }

    [HttpGet("oauth/google/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> OAuthGoogleCallback([FromQuery] string? redirectUri)
    {
        var auth = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);
        if (!auth.Succeeded)
            return BadRequest(new { message = "Không lấy được thông tin Google." });

        var email = auth.Principal?.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized(new { message = "Google account không có email." });

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            return Unauthorized(new { message = "Không phải sinh viên của trường." });
        }

        // ✅ Nếu là mail FPT → cho login luôn
        if (email.EndsWith("@fpt.edu.vn", StringComparison.OrdinalIgnoreCase))
        {
            var token = await _jwtTokenGenerator.GenerateToken(user);
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            return FinalizeOAuth(token, user.UserName, redirectUri);
        }

        // ✅ Nếu mail ngoài FPT → cần enable trước
        if (!user.IsActive)
        {
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            if (string.IsNullOrWhiteSpace(redirectUri))
                return Accepted(new { status = "need_verification", email });

            var url = AppendQuery(redirectUri, new Dictionary<string, string?>
            {
                ["status"] = "need_verification",
                ["email"] = email
            });
            return Redirect(url);
        }

        // ✅ Nếu đã active → login
        var tokenFinal = await _jwtTokenGenerator.GenerateToken(user);
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        return FinalizeOAuth(tokenFinal, user.UserName, redirectUri);
    }
    // ===========================================================
    // =========== VERIFY STUDENT (ENABLE ACCOUNT) ===============
    // ===========================================================
    public record VerifyStudentIdentityRequest(string Email, string StudentCode);

    [HttpPost("verify-student-identity")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyStudentIdentity(
        [FromBody] VerifyStudentIdentityRequest req,
        [FromServices] IEmailSender emailSender)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.StudentCode))
            return BadRequest(new { message = "Thiếu Email hoặc Mã sinh viên." });

        var email = req.Email.Trim();
        var studentCode = req.StudentCode.Trim().ToUpper();

        // 🔍 1️⃣ Tìm user theo email
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return NotFound(new { message = "Email chưa được đăng ký trong hệ thống." });

        // ❌ 2️⃣ Kiểm tra mã sinh viên có khớp không
        if (!string.Equals(user.StudentCode, studentCode, StringComparison.OrdinalIgnoreCase))
            return Unauthorized(new { message = "Mã sinh viên không khớp với email này." });

        // ✅ 3️⃣ Kích hoạt tài khoản
        user.IsActive = true;
        user.EmailConfirmed = true;

        // ✅ 4️⃣ Nếu chưa có mật khẩu → tạo mật khẩu tạm và LƯU HASH VÀO DB
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            var tempPassword = GenerateRandomPassword();

            // Dùng PasswordHasher để tạo hash đúng chuẩn
            var hasher = new PasswordHasher<UserAccount>();
            var hashedPassword = hasher.HashPassword(user, tempPassword);
            user.PasswordHash = hashedPassword;

            await _userManager.UpdateAsync(user);

            // ✉️ 5️⃣ Gửi email chứa mật khẩu tạm
            await emailSender.SendAsync(
                user.Email,
                "Mật khẩu lần đầu - F-Club",
                $@"<p>Xin chào {user.FullName ?? studentCode},</p>
               <p>Tài khoản của bạn đã được kích hoạt thành công.</p>
               <p><b>Mật khẩu tạm thời:</b> {tempPassword}</p>
               <p>Bạn có thể đăng nhập ngay bằng mật khẩu này.</p>"
            );

            return Ok(new
            {
                message = "Đã kích hoạt và tạo mật khẩu lần đầu. Mật khẩu tạm thời đã được gửi qua email.",
                email = MaskEmail(user.Email)
            });
        }

        // ✅ 6️⃣ Nếu user đã có mật khẩu
        await _userManager.UpdateAsync(user);
        return Ok(new
        {
            message = "Tài khoản đã được kích hoạt, có thể đăng nhập ngay."
        });
    }



    // ===========================================================
    // ============== DISABLE ACCOUNT (TEST) =====================
    // ===========================================================
    public record ToggleAccountRequest(string Email, bool Enable);

    [HttpPost("disable-account")]
    [AllowAnonymous]
    public async Task<IActionResult> DisableAccount([FromBody] ToggleAccountRequest req)
    {
        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user == null)
            return NotFound(new { message = "Không tìm thấy tài khoản." });

        user.IsActive = req.Enable;
        await _userManager.UpdateAsync(user);

        return Ok(new
        {
            message = req.Enable ? "Đã kích hoạt tài khoản." : "Đã vô hiệu hóa tài khoản.",
            email = user.Email,
            isActive = user.IsActive
        });
    }

    // ===========================================================
    // ===================== PASSWORD RESET ======================
    // ===========================================================
    public record ForgotPasswordStartRequest(string Email);
    public record ForgotPasswordStartResponse(string Status, string EmailMasked);
    public record ForgotPasswordConfirmRequest(string Email, string Code, string NewPassword);

    [HttpPost("password/forgot/start")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPasswordStart(
        [FromBody] ForgotPasswordStartRequest req,
        [FromServices] IVerificationCodeStore codes,
        [FromServices] IEmailSender emailSender)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Email))
            return BadRequest(new { message = "Vui lòng nhập email." });

        var email = req.Email.Trim();
        if (!IsValidEmail(email))
            return BadRequest(new { message = "Email không hợp lệ." });

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return NotFound(new { message = "Email chưa được đăng ký." });

        var code = await codes.IssueCodeAsync(email, TimeSpan.FromMinutes(10));
        await emailSender.SendAsync(
            email,
            "Mã xác nhận đặt lại mật khẩu",
            $@"<p>Xin chào {(user.UserName ?? email)},</p>
               <p>Mã xác nhận đặt lại mật khẩu của bạn là: <b>{code}</b></p>
               <p>Mã sẽ hết hạn sau 10 phút.</p>"
        );

        return Accepted(new ForgotPasswordStartResponse(
            Status: "verification_sent",
            EmailMasked: MaskEmail(email)
        ));
    }

    [HttpPost("password/forgot/confirm")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPasswordConfirm(
        [FromBody] ForgotPasswordConfirmRequest req,
        [FromServices] IVerificationCodeStore codes)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.NewPassword))
            return BadRequest(new { message = "Thiếu email, mã xác nhận hoặc mật khẩu mới." });

        var email = req.Email.Trim();
        if (!IsValidEmail(email))
            return BadRequest(new { message = "Email không hợp lệ." });

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return NotFound(new { message = "Email chưa được đăng ký." });

        if (!IsStrongPassword(req.NewPassword))
            return BadRequest(new
            {
                message = "Mật khẩu yếu.",
                rule = "Tối thiểu 8 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt."
            });

        var ok = await codes.VerifyAsync(email, req.Code, consume: true);
        if (!ok)
            return Unauthorized(new { message = "Mã xác nhận không hợp lệ hoặc đã hết hạn." });

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, req.NewPassword);

        if (!result.Succeeded)
        {
            var errs = result.Errors.Select(e => e.Description).ToArray();
            return BadRequest(new { message = "Không thể đặt lại mật khẩu.", errors = errs });
        }

        return Ok(new { message = "Đổi mật khẩu thành công." });
    }

    // ===========================================================
    // ===================== HELPERS =============================
    // ===========================================================
    private static string GenerateRandomPassword()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz123456789!@#$%^&*";
        var random = new byte[10];
        RandomNumberGenerator.Fill(random);
        return new string(random.Select(b => chars[b % chars.Length]).ToArray());
    }

    private static string MaskEmail(string email)
    {
        var at = email.IndexOf('@');
        if (at <= 1) return "***";
        var name = email[..at];
        var domain = email[at..];
        var head = name[..Math.Min(2, name.Length)];
        return head + new string('*', Math.Max(0, name.Length - 2)) + domain;
    }

    private static bool IsValidEmail(string email)
    {
        try { _ = new MailAddress(email); return true; }
        catch { return false; }
    }

    private static bool IsStrongPassword(string password)
    {
        var regex = new System.Text.RegularExpressions.Regex(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$");
        return regex.IsMatch(password);
    }

    private static string AppendQuery(string baseUrl, IDictionary<string, string?> q)
    {
        var uri = new Uri(baseUrl, UriKind.Absolute);
        var qb = System.Web.HttpUtility.ParseQueryString(uri.Query);
        foreach (var kv in q) qb[kv.Key] = kv.Value;
        var ub = new UriBuilder(uri) { Query = qb.ToString()! };
        return ub.ToString();
    }

    private IActionResult FinalizeOAuth(string token, string? username, string? redirectUri)
    {
        if (string.IsNullOrWhiteSpace(redirectUri))
            return Ok(new { token, username });

        var url = AppendQuery(redirectUri, new Dictionary<string, string?>
        {
            ["token"] = token,
            ["username"] = username
        });
        return Redirect(url);
    }
}
