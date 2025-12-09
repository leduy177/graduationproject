
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Model.Models;
using System;
using System.Collections.Generic;

namespace Data.Data
{
    public partial class SepV2Context : IdentityDbContext<UserAccount, IdentityRole<int>, int>, IAppDBContext
    {
        // public SepV2Context() { }

        public SepV2Context(DbContextOptions<SepV2Context> options) : base(options) { }

        public virtual DbSet<ActionInEvent> ActionInEvents { get; set; }

        public virtual DbSet<Activity> Activities { get; set; }

        public virtual DbSet<ActivityDetail> ActivityDetails { get; set; }

        public virtual DbSet<Approval> Approvals { get; set; }

        public virtual DbSet<Club> Clubs { get; set; }

        public virtual DbSet<ClubAccount> ClubAccounts { get; set; }

        public virtual DbSet<ClubActionEvent> ClubActionEvents { get; set; }

        public virtual DbSet<ClubInfomation> ClubInfomations { get; set; }

        public virtual DbSet<ClubEvent> ClubEvents { get; set; }

        public virtual DbSet<ClubLeader> ClubLeaders { get; set; }

        public virtual DbSet<Event> Events { get; set; }

        public virtual DbSet<Group> Groups { get; set; }

        public virtual DbSet<GroupAccount> GroupAccounts { get; set; }

        public virtual DbSet<GroupAction> GroupActions { get; set; }

        public virtual DbSet<Log> Logs { get; set; }

        public virtual DbSet<MemberAction> MemberActions { get; set; }

        public virtual DbSet<Person> Persons { get; set; }

        public virtual DbSet<PostInClub> PostInClubs { get; set; }

        public virtual DbSet<Registration> Registrations { get; set; }

        public virtual DbSet<RegistrationType> RegistrationTypes { get; set; }

        public virtual DbSet<Staff> Staff { get; set; }

        public virtual DbSet<Student> Students { get; set; }

        public virtual DbSet<StyleClub> StyleClubs { get; set; }

        public virtual DbSet<StyleEvent> StyleEvents { get; set; }

        public virtual DbSet<TypeActivity> TypeActivities { get; set; }

        public virtual DbSet<UserAccount> UserAccounts { get; set; }


        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<Calendar> Calendars { get; set; }
        public virtual DbSet<Evaluation> Evaluations { get; set; }

        public virtual DbSet<FileStorage> FileStorages { get; set; }
        public virtual DbSet<Investor> Investors { get; set; }
        public virtual DbSet<InvestorClub> InvestorClubs { get; set; }
        public virtual DbSet<InvestorEvent> InvestorEvents { get; set; }
        public virtual DbSet<TypeOfNews> TypeOfNews { get; set; }
        public virtual DbSet<News> News { get; set; }
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();


        public async Task<int> CommitChangesAsync()
        {
            return await base.SaveChangesAsync();
        }

        public DbSet<T> SetEntity<T>() where T : class
        {
            return base.Set<T>();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Chat
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasOne(d => d.User)
                      .WithMany(u => u.ChatMessages)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
            modelBuilder.Entity<ChatMessage>()
        .HasOne(m => m.Session)
        .WithMany(s => s.Messages)
        .HasForeignKey(m => m.SessionId)
        .OnDelete(DeleteBehavior.Cascade);

            // ========== Đặt tên các bảng Identity phụ ==========
            modelBuilder.Entity<UserAccount>().ToTable("UserAccount");
            modelBuilder.Entity<IdentityRole<int>>(e => e.ToTable("AspNetRoles"));
            modelBuilder.Entity<IdentityRoleClaim<int>>(e => e.ToTable("AspNetRoleClaims"));
            modelBuilder.Entity<IdentityUserClaim<int>>(e => e.ToTable("AspNetUserClaims"));
            modelBuilder.Entity<IdentityUserLogin<int>>(e => e.ToTable("AspNetUserLogins"));
            modelBuilder.Entity<IdentityUserToken<int>>(e => e.ToTable("AspNetUserTokens"));
            modelBuilder.Entity<IdentityUserRole<int>>(e => e.ToTable("AspNetUserRoles"));


            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.ToTable("UserAccount");

                // PK đã là Id (int) theo IdentityUser<int>
                entity.Property(u => u.Id).ValueGeneratedOnAdd();

                // DB: Email nvarchar(50) NOT NULL
                entity.Property(e => e.Email)
                      .HasMaxLength(50)
                      .IsRequired();

                // Giảm độ dài Identity mặc định (256) về 50 cho phù hợp DB cũ
                entity.Property(u => u.UserName).HasMaxLength(50);
                entity.Property(u => u.NormalizedUserName).HasMaxLength(50);
                entity.Property(u => u.NormalizedEmail).HasMaxLength(50);

                // Map bool <-> int (0/1) cho IsActive (DB đang là int)
                var boolToInt = new ValueConverter<bool, int>(
                    toProvider => toProvider ? 1 : 0,
                    fromProvider => fromProvider == 1
                );

                entity.Property(u => u.IsActive)
                      .HasConversion(boolToInt)
                      .HasColumnName("IsActive")
                      .HasColumnType("int")
                      .HasDefaultValue(1);

                // Index chuẩn Identity
                entity.HasIndex(u => u.NormalizedUserName)
                      .HasDatabaseName("UserNameIndex")
                      .IsUnique()
                      .HasFilter("[NormalizedUserName] IS NOT NULL");

                entity.HasIndex(u => u.NormalizedEmail)
                      .HasDatabaseName("EmailIndex");

                // KHÔNG cấu hình Role/RoleId; KHÔNG cấu hình Staff/Student trên MemberId
                // để tránh EF tạo/sửa ràng buộc ngoài ý muốn.
            });
            modelBuilder.Entity<ActionInEvent>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__ActionIn__3214EC07248FD41C");

                entity.HasOne(d => d.Event).WithMany(p => p.ActionInEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ActionInEvent_Event");
            });
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Attendan__3214EC071B4C08AA");

                entity.HasOne(d => d.Activity).WithMany(p => p.Attendances)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Attendance_MemeberAction");

                entity.HasOne(d => d.Member).WithMany(p => p.Attendances)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Attendance_Member");
            });
            modelBuilder.Entity<Activity>(entity =>
            {
                entity.HasKey(e => e.ActivityId).HasName("PK__Activity__45F4A7910178E5A2");

                entity.HasOne(d => d.Club).WithMany(p => p.Activities)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Activity__ClubId__0C85DE4D");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Activities)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Activity__Create__0D7A0286");

                entity.HasOne(d => d.Group).WithMany(p => p.Activities).HasConstraintName("FK__Activity__GroupI__0E6E26BF");

                entity.HasOne(d => d.Type).WithMany(p => p.Activities)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Activity_TypeActivity");
            });

            modelBuilder.Entity<ActivityDetail>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Activity__3214EC0753291ED2");

                entity.Property(e => e.Status);

                entity.HasOne(d => d.Activity).WithMany(p => p.ActivityDetails)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ActivityD__Activ__0F624AF8");

                entity.HasOne(d => d.AssignedToNavigation).WithMany(p => p.ActivityDetails).HasConstraintName("FK__ActivityD__Assig__10566F31");
            });

            modelBuilder.Entity<Approval>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Approval__3214EC0704824730");

                entity.HasOne(d => d.Restration).WithMany(p => p.Approvals)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Approval_Registration");

                entity.HasOne(d => d.RestrationNavigation).WithMany(p => p.Approvals)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Approval_UserAccount");
            });



            modelBuilder.Entity<Club>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Club__3214EC076A71CD16");

                entity.HasOne(d => d.Style).WithMany(p => p.Clubs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Club_Style");
            });

            modelBuilder.Entity<ClubAccount>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__ClubAcco__3214EC07BA9DA249");

                entity.HasOne(d => d.Club).WithMany(p => p.ClubAccounts)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubAccount_Club");

                entity.HasOne(d => d.ClubPost).WithMany(p => p.ClubAccounts)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubAccount_PostInClub");

                entity.HasOne(d => d.UserAccount).WithMany(p => p.ClubAccounts)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubAccount_UserAccount");
            });

            modelBuilder.Entity<ClubActionEvent>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__ClubActi__3214EC076F738436");

                entity.HasOne(d => d.ActionEvent).WithMany(p => p.ClubActionEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubActionEvent_ActionInEvent");

                entity.HasOne(d => d.ClubEvent).WithMany(p => p.ClubActionEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubActionEvent_ClubEvent");
            });

            modelBuilder.Entity<ClubEvent>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__ClubEven__3214EC07746D1FEF");

                entity.HasOne(d => d.Club).WithMany(p => p.ClubEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubEvent_Club");

                entity.HasOne(d => d.Event).WithMany(p => p.ClubEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubEvent_Event");
            });

            modelBuilder.Entity<ClubLeader>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__ClubLead__3214EC072CC72BEA");

                entity.HasOne(d => d.ClubAccount).WithMany(p => p.ClubLeaders)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubLeader_ClubAccount");

                entity.HasOne(d => d.Club).WithMany(p => p.ClubLeaders)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ClubLeader_Club");
            });
            modelBuilder.Entity<Calendar>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Calendar__3214EC07D1FB2548");

                entity.HasOne(d => d.ActivityEvent).WithMany(p => p.Calendars).HasConstraintName("FK_Calendar_ActionEvent");

                entity.HasOne(d => d.Activity).WithMany(p => p.Calendars).HasConstraintName("FK_Calendar_Activity");

                entity.HasOne(d => d.Club).WithMany(p => p.Calendars).HasConstraintName("FK_Calendar_Club");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Calendars)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Calendar_User");

                entity.HasOne(d => d.Event).WithMany(p => p.Calendars).HasConstraintName("FK_Calendar_Event");
            });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Event__3214EC07C47E2D2E");

                entity.HasOne(d => d.StyleEvent).WithMany(p => p.Events)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Event_Style");
            });
            modelBuilder.Entity<Evaluation>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Evaluati__3214EC07A2754955");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.Activity).WithMany(p => p.Evaluations)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Evaluation_MemberAction");

                entity.HasOne(d => d.Evaluator).WithMany(p => p.EvaluationEvaluators)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Evaluation_Evaluator");

                entity.HasOne(d => d.Member).WithMany(p => p.EvaluationMembers)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Evaluation_Member");
            });

            modelBuilder.Entity<FileStorage>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__FileStor__3214EC072F86781E");

                entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.Activity).WithMany(p => p.FileStorages).HasConstraintName("FK_File_Activity");

                entity.HasOne(d => d.Event).WithMany(p => p.FileStorages).HasConstraintName("FK_File_Event");

                entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.FileStorages)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_File_User");
            });


            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Groups__3214EC079CF44433");

                entity.HasOne(d => d.Club).WithMany(p => p.Groups)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Groups_Club");
            });

            modelBuilder.Entity<GroupAccount>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__GroupAcc__3214EC07F1356B79");

                entity.HasOne(d => d.ClubAccount).WithMany(p => p.GroupAccounts)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GroupAccount_ClubAccount");

                entity.HasOne(d => d.Group).WithMany(p => p.GroupAccounts)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GroupAccount_Groups");
            });

            modelBuilder.Entity<GroupAction>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__GroupAct__3214EC070A1662F1");

                entity.HasOne(d => d.ActionOfClub).WithMany(p => p.GroupActions).HasConstraintName("FK_GroupAction_ClubAction");

                entity.HasOne(d => d.EventActionOfClub).WithMany(p => p.GroupActions).HasConstraintName("FK_GroupAction_ClubActionEvent");

                entity.HasOne(d => d.Group).WithMany(p => p.GroupActions)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GroupAction_Group");
            });
            modelBuilder.Entity<Investor>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Investor__3214EC073BA7A889");
            });

            modelBuilder.Entity<InvestorClub>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Investor__3214EC070AD2B2EA");

                entity.HasOne(d => d.Club).WithMany(p => p.InvestorClubs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvestorClub_Club");

                entity.HasOne(d => d.Investor).WithMany(p => p.InvestorClubs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvestorClub_Investor");
            });

            modelBuilder.Entity<InvestorEvent>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Investor__3214EC07F6A59B9C");

                entity.HasOne(d => d.Event).WithMany(p => p.InvestorEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvestorEvent_Event");

                entity.HasOne(d => d.Investor).WithMany(p => p.InvestorEvents)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvestorEvent_Investor");
            });

            modelBuilder.Entity<Log>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Log__3214EC077CC1CE8C");

                entity.HasOne(d => d.UserAccount).WithMany(p => p.Logs)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Log_UserAccount");
            });

            modelBuilder.Entity<MemberAction>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__MemberAc__3214EC07C36D3B83");

                entity.HasOne(d => d.Account).WithMany(p => p.MemberActions)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MemberAction_ClubAccount");

                entity.HasOne(d => d.ActionOfGroup).WithMany(p => p.MemberActions)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MemberAction_GroupActionEvent");

                entity.HasOne(d => d.ActiveDetail).WithMany(p => p.MemberActions).HasConstraintName("FK_MemberAction_ActiveDetail");
            });

            modelBuilder.Entity<News>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__News__3214EC07242D967D");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.Club).WithMany(p => p.News).HasConstraintName("FK_News_Club");

                entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.News)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_News_User");

                entity.HasOne(d => d.Event).WithMany(p => p.News).HasConstraintName("FK_News_Event");

                entity.HasOne(d => d.Type).WithMany(p => p.News)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_News_Type");
            });

            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__persons__3213E83FA7581DF9");
            });

            modelBuilder.Entity<PostInClub>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__PostInCl__3214EC07CD759DE0");
            });

            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Registra__3214EC0777E0FF15");

                entity.HasOne(d => d.RegisType).WithMany(p => p.Registrations)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Registration_RegistrationType");

                entity.HasOne(d => d.UserAccount).WithMany(p => p.Registrations)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Registration_UserAccount");
            });

            modelBuilder.Entity<RegistrationType>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Registra__3214EC076A60B676");
            });

            modelBuilder.Entity<Staff>(entity =>
            {
                entity.HasKey(e => e.StaffId).HasName("PK__Staff__1963DD9CE02667C3");

                entity.HasOne(d => d.Person).WithMany(p => p.Staff)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Staff_Person");
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Students__3214EC074A323651");

                entity.HasOne(d => d.Person).WithMany(p => p.Students)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Student_Person");
            });

            modelBuilder.Entity<StyleClub>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__StyleClu__3214EC070380459A");
            });

            modelBuilder.Entity<StyleEvent>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__StyleEve__3214EC07404847B3");
            });

            modelBuilder.Entity<TypeActivity>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__TypeActi__3214EC0749F4D82D");

                entity.Property(e => e.IsActive).HasDefaultValue(1);
            });

            modelBuilder.Entity<TypeOfNews>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__TypeOfNe__3214EC07C0F50457");
            });

            OnModelCreatingPartial(modelBuilder);


            OnModelCreatingPartial(modelBuilder);
            SeedData.Seed(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

