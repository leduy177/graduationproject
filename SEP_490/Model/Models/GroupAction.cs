using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("GroupAction")]
[Index("ActionOfClubId", Name = "IX_GroupAction_ActionOfClubId")]
[Index("EventActionOfClubId", Name = "IX_GroupAction_EventActionOfClubId")]
[Index("GroupId", Name = "IX_GroupAction_GroupId")]
public partial class GroupAction
{
    [Key]
    public int Id { get; set; }

    public int GroupId { get; set; }

    public int? EventActionOfClubId { get; set; }

    public int? ActionOfClubId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    public DateTime? DeadLine { get; set; }

    public bool IsActive { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime? UpdateAt { get; set; }

    [ForeignKey("ActionOfClubId")]
    [InverseProperty("GroupActions")]
    public virtual ActivityDetail? ActionOfClub { get; set; }

    [ForeignKey("EventActionOfClubId")]
    [InverseProperty("GroupActions")]
    public virtual ClubActionEvent? EventActionOfClub { get; set; }

    [ForeignKey("GroupId")]
    [InverseProperty("GroupActions")]
    public virtual Group Group { get; set; } = null!;

    [InverseProperty("ActionOfGroup")]
    public virtual ICollection<MemberAction> MemberActions { get; set; } = new List<MemberAction>();
   
    [InverseProperty("GroupAction")]
    public virtual ICollection<FileStorage> FileStorages { get; set; } = new List<FileStorage>();
}
