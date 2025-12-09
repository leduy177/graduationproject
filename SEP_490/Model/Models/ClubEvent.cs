using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("ClubEvent")]
[Index("ClubId", Name = "IX_ClubEvent_ClubId")]
[Index("EventId", Name = "IX_ClubEvent_EventId")]
public partial class ClubEvent
{
    [Key]
    public int Id { get; set; }

    public int ClubId { get; set; }

    public int EventId { get; set; }

    public int IsActive { get; set; }

    [ForeignKey("ClubId")]
    [InverseProperty("ClubEvents")]
    public virtual Club Club { get; set; } = null!;

    [InverseProperty("ClubEvent")]
    public virtual ICollection<ClubActionEvent> ClubActionEvents { get; set; } = new List<ClubActionEvent>();

    [ForeignKey("EventId")]
    [InverseProperty("ClubEvents")]
    public virtual Event Event { get; set; } = null!;
}
