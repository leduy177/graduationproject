using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("ActivityDetail")]
[Index("ActivityId", Name = "IX_ActivityDetail_ActivityId")]
[Index("AssignedTo", Name = "IX_ActivityDetail_AssignedTo")]
public partial class ActivityDetail
{
    [Key]
    public int Id { get; set; }

    public int ActivityId { get; set; }

    [StringLength(150)]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public int? AssignedTo { get; set; }

    public Status? Status { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("ActivityId")]
    [InverseProperty("ActivityDetails")]
    public virtual Activity Activity { get; set; } = null!;

    [ForeignKey("AssignedTo")]
    [InverseProperty("ActivityDetails")]
    public virtual ClubAccount? AssignedToNavigation { get; set; }

    [InverseProperty("ActionOfClub")]
    public virtual ICollection<GroupAction> GroupActions { get; set; } = new List<GroupAction>();

    [InverseProperty("ActiveDetail")]
    public virtual ICollection<MemberAction> MemberActions { get; set; } = new List<MemberAction>();

    [InverseProperty("ActivityDetail")]
    public virtual ICollection<FileStorage> FileStorages { get; set; } = new List<FileStorage>();

}
