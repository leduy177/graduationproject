using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("MemberAction")]
[Index("AccountId", Name = "IX_MemberAction_AccountId")]
[Index("ActionOfGroupId", Name = "IX_MemberAction_ActionOfGroupId")]
[Index("ActiveDetailId", Name = "IX_MemberAction_ActiveDetailId")]
public partial class MemberAction
{
    [Key]
    public int Id { get; set; }

    public int AccountId { get; set; }

    public int ActionOfGroupId { get; set; }

    [Precision(3)]
    public DateTime? StartDate { get; set; }

    [Precision(3)]
    public DateTime? EndDate { get; set; }

    [Precision(3)]
    public DateTime? DeadLine { get; set; }

    public bool IsActive { get; set; }

    [StringLength(1)]
    public string? Rate { get; set; }

    public int? ActiveDetailId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; } 


    [ForeignKey("AccountId")]
    [InverseProperty("MemberActions")]
    public virtual ClubAccount Account { get; set; } = null!;

    [ForeignKey("ActionOfGroupId")]
    [InverseProperty("MemberActions")]
    public virtual GroupAction ActionOfGroup { get; set; } = null!;

    [ForeignKey("ActiveDetailId")]
    [InverseProperty("MemberActions")]
    public virtual ActivityDetail? ActiveDetail { get; set; }

    [InverseProperty("Activity")]
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    [InverseProperty("Activity")]
    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
}
