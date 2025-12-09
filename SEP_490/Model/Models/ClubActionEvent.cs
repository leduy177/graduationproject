using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("ClubActionEvent")]
[Index("ActionEventId", Name = "IX_ClubActionEvent_ActionEventId")]
[Index("ClubEventId", Name = "IX_ClubActionEvent_ClubEventId")]
public partial class ClubActionEvent
{
    [Key]
    public int Id { get; set; }

    public int ClubEventId { get; set; }

    public int ActionEventId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateOnly? Deadline { get; set; }

    public int IsAction { get; set; }

    [ForeignKey("ActionEventId")]
    [InverseProperty("ClubActionEvents")]
    public virtual ActionInEvent ActionEvent { get; set; } = null!;

    [ForeignKey("ClubEventId")]
    [InverseProperty("ClubActionEvents")]
    public virtual ClubEvent ClubEvent { get; set; } = null!;

    [InverseProperty("EventActionOfClub")]
    public virtual ICollection<GroupAction> GroupActions { get; set; } = new List<GroupAction>();
}
