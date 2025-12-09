using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("Event")]
[Index("StyleEventId", Name = "IX_Event_StyleEventID")]
public partial class Event
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(1)]
    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column("StyleEventID")]
    public int StyleEventId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    [InverseProperty("Event")]
    public virtual ICollection<ActionInEvent> ActionInEvents { get; set; } = new List<ActionInEvent>();

    [InverseProperty("Event")]
    public virtual ICollection<ClubEvent> ClubEvents { get; set; } = new List<ClubEvent>();

    [ForeignKey("StyleEventId")]
    [InverseProperty("Events")]
    public virtual StyleEvent StyleEvent { get; set; } = null!;
    [InverseProperty("Event")]
    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();
    [InverseProperty("Event")]
    public virtual ICollection<FileStorage> FileStorages { get; set; } = new List<FileStorage>();

    [InverseProperty("Event")]
    public virtual ICollection<InvestorEvent> InvestorEvents { get; set; } = new List<InvestorEvent>();

    [InverseProperty("Event")]
    public virtual ICollection<News> News { get; set; } = new List<News>();
    [InverseProperty("Event")]
    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
