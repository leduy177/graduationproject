using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Models;

[Table("UserAccount")]
[Index("NormalizedEmail", Name = "EmailIndex")]
[Index("StaffId", Name = "IX_UserAccount_StaffId")]
[Index("StudentId", Name = "IX_UserAccount_StudentId")]
public partial class UserAccount : IdentityUser<int>
{
    public int? MemberId { get; set; }
    public string StudentCode { get; set; }
    public string FullName { get; set; }


    // DB hiện có: IsActive INT NULL -> map bool<->int trong DbContext
    public bool IsActive { get; set; } = true;

    // ==== Navigation collections giữ lại ====
    public virtual ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    public virtual ICollection<ClubAccount> ClubAccounts { get; set; } = new List<ClubAccount>();
    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    // ==== Navigation tới Staff / Student (qua MemberId) ====
    // Giữ optional vì MemberId có thể trỏ tới Staff hoặc Student
    public virtual Student? Student { get; set; }
    public virtual Staff? Staff { get; set; }
    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

}