using Microsoft.EntityFrameworkCore;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Data
{
    public class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccount>().HasData(
               new UserAccount { Id = 1, UserName = "admin1", NormalizedUserName = "ADMIN1", Email = "admin1@fpt.edu.vn", NormalizedEmail = "ADMIN1@FPT.EDU.VN", StudentCode = "AD001", FullName = "Admin One", IsActive = true },
               new UserAccount { Id = 2, UserName = "admin2", NormalizedUserName = "ADMIN2", Email = "admin2@fpt.edu.vn", NormalizedEmail = "ADMIN2@FPT.EDU.VN", StudentCode = "AD002", FullName = "Admin Two", IsActive = true },
               new UserAccount { Id = 3, UserName = "manager1", NormalizedUserName = "MANAGER1", Email = "manager1@fpt.edu.vn", NormalizedEmail = "MANAGER1@FPT.EDU.VN", StudentCode = "MG001", FullName = "Manager One", IsActive = true },
               new UserAccount { Id = 4, UserName = "manager2", NormalizedUserName = "MANAGER2", Email = "manager2@fpt.edu.vn", NormalizedEmail = "MANAGER2@FPT.EDU.VN", StudentCode = "MG002", FullName = "Manager Two", IsActive = true },
               new UserAccount { Id = 5, UserName = "student1", NormalizedUserName = "STUDENT1", Email = "student1@fpt.edu.vn", NormalizedEmail = "STUDENT1@FPT.EDU.VN", StudentCode = "ST001", FullName = "Student One", IsActive = true },
               new UserAccount { Id = 6, UserName = "student2", NormalizedUserName = "STUDENT2", Email = "student2@fpt.edu.vn", NormalizedEmail = "STUDENT2@FPT.EDU.VN", StudentCode = "ST002", FullName = "Student Two", IsActive = true }
           );
            modelBuilder.Entity<StyleClub>().HasData(
       new StyleClub { Id = 1, Name = "Nghệ thuật - Văn hóa", IsActive = 1 },
       new StyleClub { Id = 2, Name = "Thể thao", IsActive = 1 },
       new StyleClub { Id = 3, Name = "Học thuật - Ngôn ngữ", IsActive = 1 },
       new StyleClub { Id = 4, Name = "Công nghệ - Kỹ thuật", IsActive = 1 },
       new StyleClub { Id = 5, Name = "Kinh doanh - Tài chính", IsActive = 1 },
       new StyleClub { Id = 6, Name = "Tình nguyện - Cộng đồng", IsActive = 1 },
       new StyleClub { Id = 7, Name = "Khác", IsActive = 1 }
         );

            modelBuilder.Entity<Club>().HasData(
       new Club { Id = 1, Code = "CLB001", Name = "CLB Văn hóa nghệ thuật", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 2, Code = "CLB002", Name = "CLB Melody", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 3, Code = "CLB003", Name = "CLB Tiếng Trung", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 3 },
        new Club { Id = 4, Code = "CLB004", Name = "CLB Business", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 5 },
        new Club { Id = 5, Code = "CLB005", Name = "CLB Tình nguyện – vì cộng đồng iGo", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 6 },
        new Club { Id = 6, Code = "CLB006", Name = "CLB Kỹ sư phần mềm Nhật Bản JS", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 4 },
        new Club { Id = 7, Code = "CLB007", Name = "CLB Guitar", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 8, Code = "CLB008", Name = "CLB Street Workout", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 2 },
        new Club { Id = 9, Code = "CLB009", Name = "Unicamp", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 10, Code = "CLB010", Name = "CLB F-Code", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 4 },
        new Club { Id = 11, Code = "CLB011", Name = "CLB Design", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 12, Code = "CLB012", Name = "CLB íSkate", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 2 },
        new Club { Id = 13, Code = "CLB013", Name = "CLB Photography", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 14, Code = "CLB014", Name = "CLB No Shy", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 15, Code = "CLB015", Name = "CLB Vovinam", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 2 },
        new Club { Id = 16, Code = "CLB016", Name = "Mây Mưa Club", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 1 },
        new Club { Id = 17, Code = "CLB017", Name = "Quỹ vỏ chai", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 6 },
        new Club { Id = 18, Code = "CLB018", Name = "Đội tuyển bóng đá", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 2 },
        new Club { Id = 19, Code = "CLB019", Name = "CLB Sách", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 3 },
        new Club { Id = 20, Code = "CLB020", Name = "CLB Bóng chuyền", StartDate = new DateOnly(2023, 9, 1), EndDate = null, IsActive = 1, StyleId = 2 }

    );

            modelBuilder.Entity<ClubInfomation>().HasData(
    new ClubInfomation { Id = 1, ClubId = 1, Description = "CLB Văn hóa nghệ thuật là nơi giao lưu, thể hiện tài năng và đam mê nghệ thuật của sinh viên, lan tỏa tinh thần sáng tạo và yêu cái đẹp.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 2, ClubId = 2, Description = "CLB Melody mang đến không gian âm nhạc đầy cảm xúc, nơi sinh viên cùng nhau chia sẻ và lan tỏa tình yêu với giai điệu.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 3, ClubId = 3, Description = "CLB Tiếng Trung giúp sinh viên học hỏi, giao lưu văn hóa và nâng cao khả năng ngôn ngữ Trung Hoa trong môi trường thân thiện.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 4, ClubId = 4, Description = "CLB Business là sân chơi dành cho những bạn yêu thích kinh doanh, phát triển kỹ năng lãnh đạo, đàm phán và khởi nghiệp.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 5, ClubId = 5, Description = "CLB Tình nguyện iGo là nơi những trái tim nhân ái cùng chung tay vì cộng đồng, mang yêu thương đến mọi miền.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 6, ClubId = 6, Description = "CLB Kỹ sư phần mềm Nhật Bản (JS) hướng tới đào tạo kỹ năng lập trình, văn hóa làm việc và tư duy công nghệ chuẩn Nhật Bản.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 7, ClubId = 7, Description = "CLB Guitar quy tụ những tâm hồn yêu nhạc, cùng nhau học tập, biểu diễn và lan tỏa đam mê âm thanh mộc mạc của đàn guitar.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 8, ClubId = 8, Description = "CLB Street Workout thúc đẩy tinh thần rèn luyện thể chất, xây dựng lối sống khỏe mạnh và năng động qua các bài tập ngoài trời.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 9, ClubId = 9, Description = "Unicamp là môi trường năng động nơi sinh viên được thực hành kỹ năng tổ chức sự kiện, teamwork và phát triển bản thân toàn diện.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 10, ClubId = 10, Description = "CLB F-Code là mái nhà chung của sinh viên yêu thích lập trình, cùng nhau học hỏi, chia sẻ và sáng tạo ra những sản phẩm công nghệ mới.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 11, ClubId = 11, Description = "CLB Design là nơi hội tụ những người yêu cái đẹp, đam mê thiết kế và sáng tạo ra những sản phẩm mang đậm dấu ấn cá nhân.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 12, ClubId = 12, Description = "CLB íSkate lan tỏa tinh thần thể thao, cá tính và tự do qua bộ môn trượt patin – nơi tuổi trẻ thể hiện phong cách riêng.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 13, ClubId = 13, Description = "CLB Photography giúp sinh viên nắm bắt khoảnh khắc, học hỏi kỹ năng nhiếp ảnh và chia sẻ góc nhìn nghệ thuật qua ống kính.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 14, ClubId = 14, Description = "CLB No Shy là nơi giúp sinh viên tự tin, phá bỏ rào cản bản thân, rèn luyện kỹ năng giao tiếp và biểu đạt cảm xúc.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 15, ClubId = 15, Description = "CLB Vovinam góp phần giữ gìn và phát huy tinh hoa võ thuật Việt Nam, rèn luyện thể lực, tinh thần kỷ luật và lòng tự tôn dân tộc.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 16, ClubId = 16, Description = "Mây Mưa Club mang phong cách hài hước, nơi sinh viên giao lưu, sáng tạo và thể hiện sự vui nhộn trong các hoạt động ngoại khóa.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 17, ClubId = 17, Description = "Quỹ vỏ chai khuyến khích tái chế, bảo vệ môi trường và lan tỏa ý thức sống xanh trong cộng đồng sinh viên.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 18, ClubId = 18, Description = "Đội tuyển bóng đá là nơi rèn luyện kỹ năng, tinh thần đồng đội và ý chí chiến thắng cho sinh viên yêu thể thao vua.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 19, ClubId = 19, Description = "CLB Sách lan tỏa niềm đam mê đọc, học hỏi và chia sẻ tri thức, khơi dậy tinh thần ham học hỏi trong sinh viên.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 },
    new ClubInfomation { Id = 20, ClubId = 20, Description = "CLB Bóng chuyền là nơi kết nối những người yêu thể thao, rèn luyện sức khỏe và tinh thần đoàn kết qua từng trận đấu hấp dẫn.", Email = null, Facebook = null, Instagram = null, Link = null, IsActive = 1 }
    );
            modelBuilder.Entity<Group>().HasData(
    new Group
    {
        Id = 1,
        Code = "GRP001",
        Name = "Ban Truyền thông",
        StartDate = new DateOnly(2023, 9, 1),
        EndDate = null,
        IsActive = 1,
        LeaderId = null,
        ClubId = 1
    },
    new Group
    {
        Id = 2,
        Code = "GRP002",
        Name = "Ban Sự kiện",
        StartDate = new DateOnly(2023, 9, 1),
        EndDate = null,
        IsActive = 1,
        LeaderId = null,
        ClubId = 1
    },
    new Group
    {
        Id = 3,
        Code = "GRP003",
        Name = "Ban Nhân sự",
        StartDate = new DateOnly(2023, 9, 1),
        EndDate = null,
        IsActive = 1,
        LeaderId = null,
        ClubId = 1
    },
    new Group
    {
        Id = 4,
        Code = "GRP004",
        Name = "Ban Tài chính",
        StartDate = new DateOnly(2023, 9, 1),
        EndDate = null,
        IsActive = 1,
        LeaderId = null,
        ClubId = 1
    },
    new Group
    {
        Id = 5,
        Code = "GRP005",
        Name = "Ban Văn nghệ",
        StartDate = new DateOnly(2023, 9, 1),
        EndDate = null,
        IsActive = 1,
        LeaderId = null,
        ClubId = 1
    }
);

            modelBuilder.Entity<Person>().HasData(
      new Person { Id = 1, FullName = "Nguyen Van A", Dob = new DateOnly(1995, 5, 12), Gender = "Male", Email = "nguyenvana@example.com", Phone = "0901234567", Address = "123 Le Loi, HCM", CitizenId = "012345678901", Status = 1, CreatedAt = new DateTime(2021, 5, 12), UpdatedAt = null },
      new Person { Id = 2, FullName = "Tran Thi B", Dob = new DateOnly(1998, 3, 21), Gender = "Female", Email = "tranthib@example.com", Phone = "0912345678", Address = "45 Nguyen Trai, Ha Noi", CitizenId = "012345678902", Status = 1, CreatedAt = new DateTime(2022, 3, 21), UpdatedAt = null },
      new Person { Id = 3, FullName = "Le Van C", Dob = new DateOnly(1992, 8, 10), Gender = "Male", Email = "levanc@example.com", Phone = "0923456789", Address = "12 Tran Hung Dao, Da Nang", CitizenId = "012345678903", Status = 1, CreatedAt = new DateTime(2020, 8, 10), UpdatedAt = null },
      new Person { Id = 4, FullName = "Pham Thi D", Dob = new DateOnly(1997, 9, 9), Gender = "Female", Email = "phamthid@example.com", Phone = "0934567890", Address = "99 Hai Ba Trung, HCM", CitizenId = "012345678904", Status = 1, CreatedAt = new DateTime(2023, 9, 9), UpdatedAt = null },
      new Person { Id = 5, FullName = "Hoang Van E", Dob = new DateOnly(1994, 1, 17), Gender = "Male", Email = "hoangvane@example.com", Phone = "0945678901", Address = "67 Le Duan, Da Nang", CitizenId = "012345678905", Status = 1, CreatedAt = new DateTime(2021, 1, 17), UpdatedAt = null },
      new Person { Id = 6, FullName = "Dang Thi F", Dob = new DateOnly(1996, 7, 3), Gender = "Female", Email = "dangthif@example.com", Phone = "0956789012", Address = "56 Nguyen Hue, HCM", CitizenId = "012345678906", Status = 1, CreatedAt = new DateTime(2022, 7, 3), UpdatedAt = null },
      new Person { Id = 7, FullName = "Bui Van G", Dob = new DateOnly(1993, 4, 15), Gender = "Male", Email = "buivang@example.com", Phone = "0967890123", Address = "34 Phan Dinh Phung, Ha Noi", CitizenId = "012345678907", Status = 1, CreatedAt = new DateTime(2020, 4, 15), UpdatedAt = null },
      new Person { Id = 8, FullName = "Ngo Thi H", Dob = new DateOnly(1999, 11, 22), Gender = "Female", Email = "ngothih@example.com", Phone = "0978901234", Address = "123 Tran Phu, Da Nang", CitizenId = "012345678908", Status = 1, CreatedAt = new DateTime(2023, 11, 22), UpdatedAt = null },
      new Person { Id = 9, FullName = "Do Van I", Dob = new DateOnly(1991, 2, 19), Gender = "Male", Email = "dovani@example.com", Phone = "0989012345", Address = "78 Dinh Tien Hoang, Ha Noi", CitizenId = "012345678909", Status = 1, CreatedAt = new DateTime(2021, 2, 19), UpdatedAt = null },
      new Person { Id = 10, FullName = "Vu Thi J", Dob = new DateOnly(1993, 6, 29), Gender = "Female", Email = "vuthij@example.com", Phone = "0990123456", Address = "45 Nguyen Van Linh, HCM", CitizenId = "012345678910", Status = 1, CreatedAt = new DateTime(2022, 6, 29), UpdatedAt = null },
      new Person { Id = 11, FullName = "Nguyen Van K", Dob = new DateOnly(1992, 12, 12), Gender = "Male", Email = "nguyenvank@example.com", Phone = "0909876543", Address = "22 Le Lai, Da Nang", CitizenId = "012345678911", Status = 1, CreatedAt = new DateTime(2021, 12, 12), UpdatedAt = null },
      new Person { Id = 12, FullName = "Tran Thi L", Dob = new DateOnly(1997, 5, 2), Gender = "Female", Email = "tranthil@example.com", Phone = "0918765432", Address = "66 Phan Chu Trinh, Ha Noi", CitizenId = "012345678912", Status = 1, CreatedAt = new DateTime(2022, 5, 2), UpdatedAt = null },
      new Person { Id = 13, FullName = "Le Van M", Dob = new DateOnly(1994, 8, 25), Gender = "Male", Email = "levanm@example.com", Phone = "0927654321", Address = "33 Hoang Dieu, HCM", CitizenId = "012345678913", Status = 1, CreatedAt = new DateTime(2020, 8, 25), UpdatedAt = null },
      new Person { Id = 14, FullName = "Pham Thi N", Dob = new DateOnly(1998, 9, 17), Gender = "Female", Email = "phamthin@example.com", Phone = "0936543210", Address = "78 Ba Trieu, Da Nang", CitizenId = "012345678914", Status = 1, CreatedAt = new DateTime(2023, 9, 17), UpdatedAt = null },
      new Person { Id = 15, FullName = "Hoang Van O", Dob = new DateOnly(1995, 1, 11), Gender = "Male", Email = "hoangvano@example.com", Phone = "0945432109", Address = "12 Nguyen Thai Hoc, Ha Noi", CitizenId = "012345678915", Status = 1, CreatedAt = new DateTime(2021, 1, 11), UpdatedAt = null },
      new Person { Id = 16, FullName = "Dang Thi P", Dob = new DateOnly(1996, 7, 5), Gender = "Female", Email = "dangthip@example.com", Phone = "0954321098", Address = "88 Vo Thi Sau, HCM", CitizenId = "012345678916", Status = 1, CreatedAt = new DateTime(2022, 7, 5), UpdatedAt = null },
      new Person { Id = 17, FullName = "Bui Van Q", Dob = new DateOnly(1993, 4, 13), Gender = "Male", Email = "buivanq@example.com", Phone = "0963210987", Address = "34 Ly Thuong Kiet, Ha Noi", CitizenId = "012345678917", Status = 1, CreatedAt = new DateTime(2020, 4, 13), UpdatedAt = null },
      new Person { Id = 18, FullName = "Ngo Thi R", Dob = new DateOnly(1999, 11, 7), Gender = "Female", Email = "ngothir@example.com", Phone = "0972109876", Address = "123 Nguyen Cong Tru, Da Nang", CitizenId = "012345678918", Status = 1, CreatedAt = new DateTime(2023, 11, 7), UpdatedAt = null },
      new Person { Id = 19, FullName = "Do Van S", Dob = new DateOnly(1991, 2, 18), Gender = "Male", Email = "dovans@example.com", Phone = "0981098765", Address = "78 Le Loi, HCM", CitizenId = "012345678919", Status = 1, CreatedAt = new DateTime(2021, 2, 18), UpdatedAt = null },
      new Person { Id = 20, FullName = "Vu Thi T", Dob = new DateOnly(1993, 6, 15), Gender = "Female", Email = "vuthit@example.com", Phone = "0990987654", Address = "45 Tran Quoc Toan, Ha Noi", CitizenId = "012345678920", Status = 1, CreatedAt = new DateTime(2022, 6, 15), UpdatedAt = null }
  );

            modelBuilder.Entity<Student>().HasData(
      new Student { Id = 1, StudentNo = "STU001", ClassName = "SE1701", IntakeYear = 2021, Level = null, Gpa = null, MajorId = null, PersonId = 1, Status = 1 },
      new Student { Id = 2, StudentNo = "STU002", ClassName = "SE1702", IntakeYear = 2022, Level = null, Gpa = null, MajorId = null, PersonId = 2, Status = 1 },
      new Student { Id = 3, StudentNo = "STU003", ClassName = "SE1703", IntakeYear = 2020, Level = null, Gpa = null, MajorId = null, PersonId = 3, Status = 1 },
      new Student { Id = 4, StudentNo = "STU004", ClassName = "SE1704", IntakeYear = 2023, Level = null, Gpa = null, MajorId = null, PersonId = 4, Status = 1 },
      new Student { Id = 5, StudentNo = "STU005", ClassName = "SE1705", IntakeYear = 2021, Level = null, Gpa = null, MajorId = null, PersonId = 5, Status = 1 },
      new Student { Id = 6, StudentNo = "STU006", ClassName = "SE1706", IntakeYear = 2022, Level = null, Gpa = null, MajorId = null, PersonId = 6, Status = 1 },
      new Student { Id = 7, StudentNo = "STU007", ClassName = "SE1707", IntakeYear = 2020, Level = null, Gpa = null, MajorId = null, PersonId = 7, Status = 1 },
      new Student { Id = 8, StudentNo = "STU008", ClassName = "SE1708", IntakeYear = 2023, Level = null, Gpa = null, MajorId = null, PersonId = 8, Status = 1 },
      new Student { Id = 9, StudentNo = "STU009", ClassName = "SE1709", IntakeYear = 2021, Level = null, Gpa = null, MajorId = null, PersonId = 9, Status = 1 },
      new Student { Id = 10, StudentNo = "STU010", ClassName = "SE1710", IntakeYear = 2022, Level = null, Gpa = null, MajorId = null, PersonId = 10, Status = 1 }
  );

            modelBuilder.Entity<RegistrationType>().HasData(
            new RegistrationType { Id = 1, Name = "Thành lập câu lạc bộ", IsActive = 1 },
            new RegistrationType { Id = 2, Name = "Vào câu lạc bộ", IsActive = 1 },
            new RegistrationType { Id = 3, Name = "Xin tài trợ cho câu lạc bộ", IsActive = 1 }
   );

            modelBuilder.Entity<PostInClub>().HasData(
               new PostInClub { Id = 1, Name = "ClubLeader", IsActive = 1 },
               new PostInClub { Id = 2, Name = "GroupLeader", IsActive = 1 },
               new PostInClub { Id = 3, Name = "Member", IsActive = 1 },
                 new PostInClub { Id = 4, Name = "Collab Member", IsActive = 1 }
   );
            modelBuilder.Entity<ClubAccount>().HasData(
               new ClubAccount { Id = 1, UserAccountId = 3, ClubId = 1, ClubPostId = 2, IsActive = 1 }
   );
            modelBuilder.Entity<GroupAccount>().HasData(
               new GroupAccount { Id = 1, ClubAccountId = 1, GroupId = 2, IsActive = 1 }
   );
            modelBuilder.Entity<TypeActivity>().HasData(
              new TypeActivity { Id = 1, Code = "TP01", Name = "Tuyển thành viên CLB", IsActive = 1 }
  );





        }
    }
}
