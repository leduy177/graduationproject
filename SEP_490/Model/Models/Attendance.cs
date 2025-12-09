using System;
using System.Collections.Generic;

namespace Model.Models;

public partial class Attendance
{
    public int Id { get; set; }

    public int ActivityId { get; set; }

    public int MemberId { get; set; }

    public string Status { get; set; } = null!;

    public string? Note { get; set; }

    public DateTime? CheckInTime { get; set; }

    public virtual MemberAction Activity { get; set; } = null!;

    public virtual ClubAccount Member { get; set; } = null!;
}
