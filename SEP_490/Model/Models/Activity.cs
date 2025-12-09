using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("Activity")]
[Index("ClubId", Name = "IX_Activity_ClubId")]
[Index("CreatedBy", Name = "IX_Activity_CreatedBy")]
[Index("GroupId", Name = "IX_Activity_GroupId")]
[Index("TypeId", Name = "IX_Activity_TypeId")]
public partial class Activity
{
    [Key]
    public int ActivityId { get; set; }

    public int ClubId { get; set; }

    public int? GroupId { get; set; }

    [StringLength(150)]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public DateOnly ActivityDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateOnly StartDate { get; set; }
    public string? MainImage {  get; set; }
    public string? BackGround {  get; set; } 

    public int CreatedBy { get; set; }

    public Status Status { get; set; }

    public string? Address { get; set; }

    public int TypeId { get; set; }
    public bool IsActive { get; set; } 

    [InverseProperty("Activity")]
    public virtual ICollection<ActivityDetail> ActivityDetails { get; set; } = new List<ActivityDetail>();

    [ForeignKey("ClubId")]
    [InverseProperty("Activities")]
    public virtual Club Club { get; set; } = null!;

    [ForeignKey("CreatedBy")]
    [InverseProperty("Activities")]
    public virtual ClubAccount CreatedByNavigation { get; set; } = null!;

    [ForeignKey("GroupId")]
    [InverseProperty("Activities")]
    public virtual Group? Group { get; set; }

    [ForeignKey("TypeId")]
    [InverseProperty("Activities")]
    public virtual TypeActivity Type { get; set; } = null!;
    [InverseProperty("Activity")]
    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();

    [InverseProperty("Activity")]
    public virtual ICollection<FileStorage> FileStorages { get; set; } = new List<FileStorage>();

    [InverseProperty("Activity")]
    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
public enum Status
{
    None = 0,
    // Approval (1xx)
    PendingLeader = 101,
    PendingManager = 102,
    RejectedByLeader = 104,
    RejectedByManager = 105,

    // Activity (2xx)
    NotStarted = 201,
    InProgress = 202,
    Finished = 203,
    Cancelled = 204
}