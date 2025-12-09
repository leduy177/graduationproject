using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("ActionInEvent")]
[Index("EventId", Name = "IX_ActionInEvent_EventId")]
public partial class ActionInEvent
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int IsAction { get; set; }

    public DateOnly? Deadline { get; set; }

    public int EventId { get; set; }

    [InverseProperty("ActionEvent")]
    public virtual ICollection<ClubActionEvent> ClubActionEvents { get; set; } = new List<ClubActionEvent>();

    [InverseProperty("ActivityEvent")]
    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();

    [ForeignKey("EventId")]
    [InverseProperty("ActionInEvents")]
    public virtual Event Event { get; set; } = null!;
}
