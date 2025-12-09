using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Index("ClubId", Name = "IX_Groups_ClubId")]
public partial class Group
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int IsActive { get; set; }

    public int? LeaderId { get; set; }

    public int ClubId { get; set; }

    [InverseProperty("Group")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    [ForeignKey("ClubId")]
    [InverseProperty("Groups")]
    public virtual Club Club { get; set; } = null!;

    [InverseProperty("Group")]
    public virtual ICollection<GroupAccount> GroupAccounts { get; set; } = new List<GroupAccount>();

    [InverseProperty("Group")]
    public virtual ICollection<GroupAction> GroupActions { get; set; } = new List<GroupAction>();
}
