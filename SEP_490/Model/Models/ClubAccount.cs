using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("ClubAccount")]
[Index("ClubId", Name = "IX_ClubAccount_ClubId")]
[Index("ClubPostId", Name = "IX_ClubAccount_ClubPostId")]
[Index("UserAccountId", Name = "IX_ClubAccount_UserAccountId")]
public partial class ClubAccount
{
    [Key]
    public int Id { get; set; }

    public int UserAccountId { get; set; }

    public int ClubId { get; set; }

    [StringLength(50)]
    public string? AccountName { get; set; }

    public int IsActive { get; set; }

    /*[StringLength(50)]
    public string? Password { get; set; }*/

    public int ClubPostId { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    [InverseProperty("AssignedToNavigation")]
    public virtual ICollection<ActivityDetail> ActivityDetails { get; set; } = new List<ActivityDetail>();

    [ForeignKey("ClubId")]
    [InverseProperty("ClubAccounts")]
    public virtual Club Club { get; set; } = null!;

    [InverseProperty("ClubAccount")]
    public virtual ICollection<ClubLeader> ClubLeaders { get; set; } = new List<ClubLeader>();

    [ForeignKey("ClubPostId")]
    [InverseProperty("ClubAccounts")]
    public virtual PostInClub ClubPost { get; set; } = null!;

    [InverseProperty("ClubAccount")]
    public virtual ICollection<GroupAccount> GroupAccounts { get; set; } = new List<GroupAccount>();

    [InverseProperty("Account")]
    public virtual ICollection<MemberAction> MemberActions { get; set; } = new List<MemberAction>();

    [InverseProperty("Evaluator")]
    public virtual ICollection<Evaluation> EvaluationEvaluators { get; set; } = new List<Evaluation>();
    [InverseProperty("Member")]
    public virtual ICollection<Evaluation> EvaluationMembers { get; set; } = new List<Evaluation>();
    [InverseProperty("Member")]
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    [ForeignKey("UserAccountId")]
    [InverseProperty("ClubAccounts")]
    public virtual UserAccount UserAccount { get; set; } = null!;
    // [InverseProperty("CreatedByNavigation")]
    [InverseProperty(nameof(Calendar.CreatedByNavigation))]

    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();

    [InverseProperty("UploadedByNavigation")]
    public virtual ICollection<FileStorage> FileStorages { get; set; } = new List<FileStorage>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<News> News { get; set; } = new List<News>();


}
