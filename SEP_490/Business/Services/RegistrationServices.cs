using Business.DTOs.Registration;
using Business.IServices;
using Business.Page;
using Business.ViewModel;
using Data.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Model.IRepository;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IEmailSender = Business.IServices.IEmailSender;

namespace Business.Services
{
    public class RegistrationServices : IRegistrationServices
    {
        private readonly IDBContext _dbContext;
        private readonly IBaseRepositoty<Registration> _regisRepository;
        private readonly IBaseRepositoty<Person> _personRepository;
        private readonly IBaseRepositoty<Student> _studentRepository;
        private readonly IBaseRepositoty<ClubAccount> _clubAccountRepository;
        private readonly IBaseRepositoty<GroupAccount> _groupAccountRepository;
        private readonly IBaseRepositoty<Approval> _approvalRepository;
        private readonly IBaseRepositoty<Club> _clubRepository;
        private readonly IBaseRepositoty<ClubLeader> _clubLeaderRepository;
        private readonly UserManager<UserAccount> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IEmailSender _emailSender;
        private readonly INotificationService _notify;

        public RegistrationServices(
            IDBContext dbContext,
            IBaseRepositoty<Registration> regisRepository,
            IBaseRepositoty<Person> personRepository,
            IBaseRepositoty<Student> studentRepository,
            UserManager<UserAccount> userManager,
            IBaseRepositoty<ClubAccount> clubAccountRepository,
            IBaseRepositoty<GroupAccount> groupAccountRepository,
            IBaseRepositoty<Approval> approvalRepository,
            RoleManager<IdentityRole<int>> roleManager,
            IBaseRepositoty<Club> clubRepository,
            IBaseRepositoty<ClubLeader> clubLeaderRepository,
            INotificationService notify,
            IEmailSender emailSender)
        {
            _dbContext = dbContext;
            _regisRepository = regisRepository;
            _personRepository = personRepository;
            _studentRepository = studentRepository;
            _userManager = userManager;
            _clubAccountRepository = clubAccountRepository;
            _groupAccountRepository = groupAccountRepository;
            _approvalRepository = approvalRepository;
            _roleManager = roleManager;
            _clubRepository = clubRepository;
            _clubLeaderRepository = clubLeaderRepository;
            _notify = notify;
            _emailSender = emailSender;
        }

        #region Helpers
        private SepV2Context? Ef() => _dbContext as SepV2Context;

        private async Task<string?> GetClubNameAsync(int? clubId)
        {
            if (!clubId.HasValue) return null;
            var ctx = Ef();
            return await ctx?.Clubs.AsNoTracking()
                .Where(c => c.Id == clubId.Value)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();
        }

        private async Task<string?> GetGroupNameAsync(int? groupId)
        {
            if (!groupId.HasValue) return null;
            var ctx = Ef();
            return await ctx?.Groups.AsNoTracking()
                .Where(g => g.Id == groupId.Value)
                .Select(g => g.Name)
                .FirstOrDefaultAsync();
        }

        private async Task SendEmailAsync(string to, string subject, string html)
        {
            try { await _emailSender.SendAsync(to, subject, html); }
            catch (Exception ex) { Console.WriteLine($"[Email Error] {ex.Message}"); }
        }
        #endregion

        #region Register to Join Club
        public async Task<string> AddNewRegisterToJoinClub(JoinToClubDTO request, UserAccount account)
        {
            if (request == null) return "Yêu cầu không hợp lệ";

            var exists = await _regisRepository.GetAllAsync(x =>
                x.UserAccountId == account.Id &&
                x.ClubId == request.ClubId &&
                x.GroupId == request.GroupId &&
                x.Status != 0);

            if (exists.Any())
                return "Đơn của bạn đang ở trạng thái duyệt, không thể tạo thêm đơn.";

            var registration = new Registration()
            {
                UserAccountId = account.Id,
                RegisTypeId = 2,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Status = 1,
                ClubId = request.ClubId,
                GroupId = request.GroupId,
                Motivation = request.Motivation,
            };

            var created = await _regisRepository.CreateAsync(registration);
            if (created == null) return "Không thể đăng ký";

            var clubName = await GetClubNameAsync(request.ClubId);
            var groupName = await GetGroupNameAsync(request.GroupId);

            await _notify.NotifyUserAsync(account.Id, "club.register.submitted", new
            {
                registrationId = created.Id,
                clubId = request.ClubId,
                clubName,
                groupId = request.GroupId,
                groupName,
                status = "SUBMITTED",
                at = DateTime.UtcNow
            });

            await _notify.NotifyRoleAsync("STAFF", "club.register.new", new
            {
                applicantUserId = account.Id,
                registrationId = created.Id,
                clubId = request.ClubId,
                clubName,
                groupId = request.GroupId,
                groupName,
                motivation = request.Motivation,
                at = DateTime.UtcNow
            });

            return "Tạo đơn đăng ký vào câu lạc bộ thành công";
        }
        #endregion
        #region Approve/Reject Register
        public async Task<string> ApproveRegisterToClubForm(int regisId, UserAccount account, int groupId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 1 && x.GroupId == groupId);
            if (regis == null) return "Không thấy đơn để duyệt";

            regis.Status = 2;
            await _regisRepository.UpdateASync(regis);
            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow),
            });

            var clubName = await GetClubNameAsync(regis.ClubId);
            var groupName = await GetGroupNameAsync(regis.GroupId);

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.register.approvedInterview", new
            {
                registrationId = regisId,
                clubId = regis.ClubId,
                clubName,
                groupId = regis.GroupId,
                groupName,
                status = "INTERVIEW_APPROVED",
                at = DateTime.UtcNow
            });

            var user = await _userManager.FindByIdAsync(regis.UserAccountId.ToString());
            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                var vn = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                var sentAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vn);
                var html = $@"
<p>Xin chào <b>{user.UserName}</b>,</p>
<p>Bạn đã được duyệt vào vòng phỏng vấn của <b>{clubName}</b>{(groupName != null ? $" (Nhóm: {groupName})" : "")}.</p>
<p>Địa điểm: <b>Đại học FPT - Phòng BE203</b></p>
<hr><p><small>Gửi lúc: {sentAt:dd/MM/yyyy HH:mm}</small></p>";
                await SendEmailAsync(user.Email, $"[CLB {clubName}] Mời bạn tham gia phỏng vấn", html);
            }

            return "Đơn xin duyệt vào vòng phỏng vấn được chấp nhận";
        }

        public async Task<string> RejectegisterToClubForm(int regisId, UserAccount account, int groupId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 1 && x.GroupId == groupId);
            if (regis == null) return "Không thấy đơn để duyệt";

            regis.Status = 0;
            await _regisRepository.UpdateASync(regis);
            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            var clubName = await GetClubNameAsync(regis.ClubId);
            var groupName = await GetGroupNameAsync(regis.GroupId);

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.register.rejected", new
            {
                registrationId = regisId,
                clubId = regis.ClubId,
                clubName,
                groupId = regis.GroupId,
                groupName,
                reason = "FORM_REJECTED",
                at = DateTime.UtcNow
            });

            return "Đơn xin duyệt vào vòng phỏng vấn không được chấp nhận";
        }

        public async Task<string> ApproveAllRegisterToClubForm(UserAccount account, int activityId, int groupId)
        {
            var list = await _regisRepository.GetAllAsync(x => x.ActivityId == activityId && x.GroupId == groupId && x.Activity.IsActive == true);
            if (list == null || !list.Any())
                return "Không có đơn nào trong activity này.";

            foreach (var regis in list)
            {
                regis.Status = 2;
                await _regisRepository.UpdateASync(regis);
                await _approvalRepository.CreateAsync(new Approval()
                {
                    RestrationId = regis.Id,
                    ApproveBy = account.Id,
                    ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow),
                });

                var clubName = await GetClubNameAsync(regis.ClubId);
                var groupName = await GetGroupNameAsync(regis.GroupId);

                await _notify.NotifyUserAsync(regis.UserAccountId, "club.register.approvedInterview", new
                {
                    registrationId = regis.Id,
                    clubId = regis.ClubId,
                    clubName,
                    groupId = regis.GroupId,
                    groupName,
                    status = "INTERVIEW_APPROVED",
                    at = DateTime.UtcNow
                });

                var user = await _userManager.FindByIdAsync(regis.UserAccountId.ToString());
                if (user != null && !string.IsNullOrWhiteSpace(user.Email))
                {
                    var vn = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                    var sentAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vn);
                    var html = $@"
<p>Xin chào <b>{user.UserName}</b>,</p>
<p>Bạn đã được duyệt vào vòng phỏng vấn của <b>{clubName}</b>.</p>
<p>Địa điểm: <b>Đại học FPT - Phòng BE203</b></p>
<hr><p><small>Gửi lúc: {sentAt:dd/MM/yyyy HH:mm}</small></p>";
                    await SendEmailAsync(user.Email, $"[CLB {clubName}] Mời bạn tham gia phỏng vấn", html);
                }
            }
            return "Duyệt tất cả đơn thành công";
        }

        public async Task<string> RejectAllRegisterToClubForm(UserAccount account, int activityId, int groupId)
        {
            var list = await _regisRepository.GetAllAsync(x => x.ActivityId == activityId && x.GroupId == groupId && x.Activity.IsActive == true);
            if (list == null || !list.Any())
                return "Không có đơn nào trong activity này.";

            foreach (var regis in list)
            {
                regis.Status = 0;
                await _regisRepository.UpdateASync(regis);
                await _approvalRepository.CreateAsync(new Approval()
                {
                    RestrationId = regis.Id,
                    ApproveBy = account.Id,
                    ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow),
                });

                var clubName = await GetClubNameAsync(regis.ClubId);
                var groupName = await GetGroupNameAsync(regis.GroupId);

                await _notify.NotifyUserAsync(regis.UserAccountId, "club.register.rejected", new
                {
                    registrationId = regis.Id,
                    clubId = regis.ClubId,
                    clubName,
                    groupId = regis.GroupId,
                    groupName,
                    reason = "FORM_REJECTED",
                    at = DateTime.UtcNow
                });
            }
            return "Từ chối tất cả đơn thành công";
        }
        #endregion
        #region Interview Approve / Reject
        public async Task<string> ApproveInterview(int regisId, UserAccount account, int groupId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 2 && x.GroupId == groupId && x.Activity.IsActive == true);
            if (regis == null) return "Không tìm thấy đơn phỏng vấn";

            regis.Status = 3;
            await _regisRepository.UpdateASync(regis);

            var clubAccount = new ClubAccount()
            {
                UserAccountId = regis.UserAccountId,
                ClubId = regis.ClubId!.Value,
                IsActive = 1,
                ClubPostId = 4,
                AccountName = $"FPT{regis.UserAccountId}"
            };
            await _clubAccountRepository.CreateAsync(clubAccount);

            var groupAccount = new GroupAccount()
            {
                ClubAccountId = clubAccount.Id,
                GroupId = regis.GroupId!.Value,
                IsActive = 1
            };
            await _groupAccountRepository.CreateAsync(groupAccount);

            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            // Update Role
            var user = await _userManager.FindByIdAsync(regis.UserAccountId.ToString());
            if (user != null)
            {
                if (await _userManager.IsInRoleAsync(user, "VIEWER"))
                    await _userManager.RemoveFromRoleAsync(user, "VIEWER");

                if (!await _roleManager.RoleExistsAsync("MEMBER"))
                    await _roleManager.CreateAsync(new IdentityRole<int>("MEMBER"));

                await _userManager.AddToRoleAsync(user, "MEMBER");
            }

            var clubName = await GetClubNameAsync(regis.ClubId);
            var groupName = await GetGroupNameAsync(regis.GroupId);

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.interview.approved", new
            {
                registrationId = regisId,
                clubId = regis.ClubId,
                clubName,
                groupId = regis.GroupId,
                groupName,
                status = "COLLABORATOR",
                at = DateTime.UtcNow
            });

            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                var vn = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                var sentAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vn);
                var html = $@"
<p>Xin chào <b>{user.UserName}</b>,</p>
<p>Chúc mừng bạn đã vượt qua vòng phỏng vấn và chính thức trở thành <b>Cộng tác viên</b> của <b>{clubName}</b>!</p>
<ul>
<li><b>Nhóm:</b> {groupName}</li>
<li><b>Thời gian xác nhận:</b> {sentAt:dd/MM/yyyy HH:mm}</li>
</ul>
<p>Trân trọng,<br><i>Ban Quản Trị CLB</i></p>";
                await SendEmailAsync(user.Email, $"🎉 Chúc mừng bạn trở thành Cộng tác viên {clubName}", html);
            }

            return "Đã vượt qua vòng phỏng vấn , là cộng tác viên ";
        }

        public async Task<string> Rejectnterview(int regisId, UserAccount account, int groupId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 2 && x.GroupId == groupId && x.Activity.IsActive == true);
            if (regis == null) return "Không tìm thấy đơn phỏng vấn";

            regis.Status = 0;
            await _regisRepository.UpdateASync(regis);
            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            var clubName = await GetClubNameAsync(regis.ClubId);
            var groupName = await GetGroupNameAsync(regis.GroupId);

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.interview.rejected", new
            {
                registrationId = regisId,
                clubId = regis.ClubId,
                clubName,
                groupId = regis.GroupId,
                groupName,
                reason = "INTERVIEW_REJECTED",
                at = DateTime.UtcNow
            });

            return "Không vượt qua vòng phỏng vấn";
        }
        #endregion

        #region Become Member (Approve / Reject)
        public async Task<string> ApproveToBecomeMember(int regisId, int clubAccountId, UserAccount account, int groupId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 3 && x.GroupId == groupId);
            if (regis == null) return "Không tìm thấy cộng tác viên";

            regis.Status = 4;
            await _regisRepository.UpdateASync(regis);

            var clubAccount = await _clubAccountRepository.GetByIdAsync(clubAccountId);
            if (clubAccount == null) return "Không tìm thấy tài khoản cộng tác viên";

            clubAccount.ClubPostId = 3; // thành viên chính thức
            await _clubAccountRepository.UpdateASync(clubAccount);

            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            var clubName = await GetClubNameAsync(regis.ClubId);
            var groupName = await GetGroupNameAsync(regis.GroupId);

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.member.approved", new
            {
                registrationId = regisId,
                clubAccountId,
                clubId = regis.ClubId,
                clubName,
                groupId = regis.GroupId,
                groupName,
                status = "MEMBER",
                at = DateTime.UtcNow
            });

            return "Chính thức trở thành thành viên của CLB";
        }

        public async Task<string> RejectToBecomeMember(int regisId, int clubAccountId, UserAccount account, int groupId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 3 && x.GroupId == groupId);
            if (regis == null) return "Không tìm thấy cộng tác viên";

            regis.Status = 0;
            await _regisRepository.UpdateASync(regis);

            var clubAccount = await _clubAccountRepository.GetByIdAsync(clubAccountId);
            if (clubAccount == null) return "Không tìm thấy tài khoản cộng tác viên";

            clubAccount.IsActive = 0;
            await _clubAccountRepository.UpdateASync(clubAccount);

            var groupAccount = await _groupAccountRepository.GetByIdAsync(x => x.ClubAccountId == clubAccountId && x.GroupId == regis.GroupId);
            if (groupAccount != null)
            {
                groupAccount.IsActive = 0;
                await _groupAccountRepository.UpdateASync(groupAccount);
            }

            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            int activeCount = await _clubAccountRepository.CountAsync(x => x.IsActive == 1 && x.UserAccountId == account.Id);
            if (activeCount == 0)
            {
                var user = await _userManager.FindByIdAsync(regis.UserAccountId.ToString());
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "MEMBER"))
                        await _userManager.RemoveFromRoleAsync(user, "MEMBER");

                    if (!await _roleManager.RoleExistsAsync("VIEWER"))
                        await _roleManager.CreateAsync(new IdentityRole<int>("VIEWER"));

                    await _userManager.AddToRoleAsync(user, "VIEWER");
                }
            }

            var clubName = await GetClubNameAsync(regis.ClubId);
            var groupName = await GetGroupNameAsync(regis.GroupId);

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.member.rejected", new
            {
                registrationId = regisId,
                clubAccountId,
                clubId = regis.ClubId,
                clubName,
                groupId = regis.GroupId,
                groupName,
                reason = "MEMBER_REJECTED",
                at = DateTime.UtcNow
            });

            return "Không vượt qua thử thách cộng tác viên";
        }
        #endregion
        #region Create New Club
        public async Task<string> CreateNewClub(CreateNewClubDTO request, UserAccount account)
        {
            if (request == null)
                return "Yêu cầu không hợp lệ.";

            var registration = new Registration()
            {
                UserAccountId = account.Id,
                RegisTypeId = 1,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                Status = 1,
                NewClubName = request.NewClubName,
                StyleId = request.StyleClubId,
                Motivation = request.EstablishmentReason,
            };

            var created = await _regisRepository.CreateAsync(registration);
            if (created == null)
                return "Không thể đăng ký";

            await _notify.NotifyUserAsync(account.Id, "club.create.submitted", new
            {
                registrationId = created.Id,
                clubName = request.NewClubName,
                at = DateTime.UtcNow
            });

            await _notify.NotifyRoleAsync("STAFF", "club.create.new", new
            {
                registrationId = created.Id,
                applicantUserId = account.Id,
                clubName = request.NewClubName,
                styleId = request.StyleClubId,
                at = DateTime.UtcNow
            });

            return "Tạo đơn đăng ký thành lập CLB mới thành công";
        }

        public async Task<string> ApproveCreateNewClubForm(int regisId, UserAccount account)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 1);
            if (regis == null) return "Không tìm thấy đơn đăng ký thành lập CLB";

            regis.Status = 2;
            await _regisRepository.UpdateASync(regis);

            var maxId = await _clubRepository.GetMaxAsync(x => x.Id);
            string newCode = $"CLB{(maxId + 1).ToString("D3")}";

            var club = new Club()
            {
                Code = newCode,
                Name = regis.NewClubName,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                IsActive = 1,
                StyleId = regis.StyleId!.Value
            };
            var createdClub = await _clubRepository.CreateAsync(club);
            if (createdClub == null)
                return "Không thể tạo mới CLB";

            var clubAccount = new ClubAccount()
            {
                UserAccountId = regis.UserAccountId,
                ClubId = club.Id,
                IsActive = 1,
                ClubPostId = 1,
                AccountName = $"FPT{regis.UserAccountId}"
            };
            await _clubAccountRepository.CreateAsync(clubAccount);

            var leader = new ClubLeader()
            {
                ClubId = club.Id,
                ClubAccountId = clubAccount.Id,
                IsActive = 1
            };
            await _clubLeaderRepository.CreateAsync(leader);

            var user = await _userManager.FindByIdAsync(regis.UserAccountId.ToString());
            if (user != null)
            {
                if (await _userManager.IsInRoleAsync(user, "VIEWER"))
                    await _userManager.RemoveFromRoleAsync(user, "VIEWER");

                if (!await _roleManager.RoleExistsAsync("MEMBER"))
                    await _roleManager.CreateAsync(new IdentityRole<int>("MEMBER"));

                await _userManager.AddToRoleAsync(user, "MEMBER");
            }

            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.create.approved", new
            {
                registrationId = regisId,
                clubId = club.Id,
                clubCode = club.Code,
                clubName = club.Name,
                at = DateTime.UtcNow
            });

            return "Tạo thành công CLB mới";
        }

        public async Task<string> RejectCreateNewClubForm(int regisId, UserAccount account)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.Status == 1);
            if (regis == null) return "Không tìm thấy đơn đăng ký thành lập CLB";

            regis.Status = 0;
            await _regisRepository.UpdateASync(regis);

            await _approvalRepository.CreateAsync(new Approval()
            {
                RestrationId = regisId,
                ApproveBy = account.Id,
                ApproveAt = DateOnly.FromDateTime(DateTime.UtcNow)
            });

            await _notify.NotifyUserAsync(regis.UserAccountId, "club.create.rejected", new
            {
                registrationId = regisId,
                reason = "FORM_REJECTED",
                at = DateTime.UtcNow
            });

            return "Đơn xin tạo CLB mới không được phê duyệt";
        }
        #endregion

        #region Viewer Verification
        public async Task<string> ApproveViewerInformation(VerifyAccountDTO request, UserAccount account)
        {
            if (account.MemberId != null)
                return "Tài khoản đã được xác thực trước đó.";

            if (request == null)
                return "Yêu cầu không hợp lệ";

            var student = await _studentRepository.GetByIdAsync(x => x.StudentNo == request.StudentNo && x.Status == 1);
            if (student == null)
                return "Thông tin bạn cung cấp không chính xác";

            account.MemberId = student.Id;
            await _userManager.UpdateAsync(account);

            await _notify.NotifyUserAsync(account.Id, "viewer.info.approved", new
            {
                studentId = student.Id,
                at = DateTime.UtcNow
            });

            return "Xác nhận thành công";
        }
        #endregion

        #region Get & Pagination
        public async Task<IEnumerable<Registration>> GetAll()
        {
            var list = await _regisRepository.GetAllAsync();
            return list;
        }

        public async Task<PageResult<Registration>> GetAll(string? keyword, Pagination pagination)
        {
            var list = await _regisRepository.GetAllAsync();
            if (!string.IsNullOrEmpty(keyword))
                list = list.Where(x => x.Motivation.ToLower().Contains(keyword.ToLower()));

            pagination.TotalCount = list.Count();
            var result = PageResult<Registration>.ToPageResult(pagination, list);
            return new PageResult<Registration>(pagination, result);
        }

        public async Task<IEnumerable<Registration>> GetByType(int TypeId)
        {
            var list = await _regisRepository.GetAllAsync(x => x.RegisTypeId == TypeId);
            return list ?? new List<Registration>();
        }

        public async Task<IEnumerable<Registration>> GetByTypeAndStatus(int TypeId, int status)
        {
            var context = _dbContext as SepV2Context;
            if (context == null) return new List<Registration>();

            var list = await context.Registrations
                .Include(x => x.UserAccount)
                .Where(x => x.RegisTypeId == TypeId && x.Status == status)
                .Select(x => new Registration
                {
                    Id = x.Id,
                    UserAccountId = x.UserAccountId,
                    RegisTypeId = x.RegisTypeId,
                    StartDate = x.StartDate,
                    ClubId = x.ClubId,
                    GroupId = x.GroupId,
                    Motivation = x.Motivation,
                    NewClubName = x.NewClubName,
                    StyleId = x.StyleId,
                    Status = x.Status,
                    UserAccount = new UserAccount
                    {
                        Id = x.UserAccount.Id,
                        UserName = x.UserAccount.UserName,
                        Email = x.UserAccount.Email
                    }
                }).ToListAsync();

            return list;
        }

        public async Task<string> getStatusOfRegister(int regisId, int accountId)
        {
            var regis = await _regisRepository.GetByIdAsync(x => x.Id == regisId && x.UserAccountId==accountId);
            if (regis == null) return "Không tìm thấy đơn đăng ký";

            if (regis.RegisTypeId == 2)
            {
                return regis.Status switch
                {
                    0 => "Đơn của bạn đã bị từ chối, hẹn bạn lần sau.",
                    1 => "Đơn đăng ký của bạn đang chờ phê duyệt.",
                    2 => "Bạn đã được duyệt vào vòng phỏng vấn.",
                    3 => "Bạn đã vượt qua vòng phỏng vấn, trở thành cộng tác viên.",
                    4 => "Bạn đã là thành viên chính thức của CLB.",
                    _ => "Trạng thái không xác định."
                };
            }
            else
            {
                return regis.Status switch
                {
                    0 => "Đơn của bạn không được duyệt.",
                    1 => "Đơn của bạn đang chờ phê duyệt.",
                    2 => "Đơn của bạn đã được phê duyệt.",
                    _ => "Trạng thái không xác định."
                };
            }
        }
        
             public async Task<IEnumerable<RegistrationStatusVM>> getStatusOfAllRegister(int accountId)
        {
            var regis = await _regisRepository.GetAllAsync(x =>x.UserAccountId == accountId);
            if (regis == null || !regis.Any())
                return Array.Empty<RegistrationStatusVM>();

            var result = regis.Select(r => new RegistrationStatusVM
            {
                RegistrationId = r.Id,
                RegisTypeId = r.RegisTypeId,
                Status = r.Status,
                Message = MapStatusMessage(r.RegisTypeId, r.Status)
            })
      .ToList();

            return result;
            
        }
        private static string MapStatusMessage(int regisTypeId, int status)
        {
            // RegisTypeId == 2: luồng có phỏng vấn/cộng tác viên/thành viên
            if (regisTypeId == 2)
            {
                return status switch
                {
                    0 => "Đơn của bạn đã bị từ chối, hẹn bạn lần sau.",
                    1 => "Đơn đăng ký của bạn đang chờ phê duyệt.",
                    2 => "Bạn đã được duyệt vào vòng phỏng vấn.",
                    3 => "Bạn đã vượt qua vòng phỏng vấn, trở thành cộng tác viên.",
                    4 => "Bạn đã là thành viên chính thức của CLB.",
                    _ => "Trạng thái không xác định."
                };
            }

            // Các loại đơn khác
            return status switch
            {
                0 => "Đơn của bạn không được duyệt.",
                1 => "Đơn của bạn đang chờ phê duyệt.",
                2 => "Đơn của bạn đã được phê duyệt.",
                _ => "Trạng thái không xác định."
            };
        }

        public async Task<PageResult<Registration>> getAllRegistrationInActivity(string? keyword, Pagination pagination, int activity)
        {
            var list = await _regisRepository.GetAllAsync(x => x.ActivityId == activity,
                x => x.RegisType,
                x => x.Activity,
                x => x.Event);

            if (!string.IsNullOrEmpty(keyword))
                list = list.Where(x => x.RegisType.Name.ToLower().Contains(keyword.ToLower()));

            pagination.TotalCount = list.Count();
            var result = PageResult<Registration>.ToPageResult(pagination, list);
            return new PageResult<Registration>(pagination, result);
        }
        #endregion
    }
}
