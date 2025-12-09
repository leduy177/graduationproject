using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Models;

public partial class Calendar
{
    public int Id { get; set; }

    public string? Title { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int? ClubId { get; set; }

    public int? EventId { get; set; }

    public int? ActivityId { get; set; }

    public int? ActivityEventId { get; set; }

    public int CreatedBy { get; set; }

    public virtual Activity? Activity { get; set; }

    public virtual ActionInEvent? ActivityEvent { get; set; }

    public virtual Club? Club { get; set; }

    [ForeignKey(nameof(CreatedBy))]
    public virtual ClubAccount CreatedByNavigation { get; set; } = null!;

    public virtual Event? Event { get; set; }
}
