using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("Club")]
[Index("StyleId", Name = "IX_Club_StyleId")]
public partial class Club
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    [Unicode(true)]
    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int IsActive { get; set; }

    public int StyleId { get; set; }
    
    [Unicode(false)]
    public string? FileImage {  get; set; }

    [InverseProperty("Club")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    [InverseProperty("Club")]
    public virtual ICollection<ClubAccount> ClubAccounts { get; set; } = new List<ClubAccount>();

    [InverseProperty("Club")]
    public virtual ICollection<ClubEvent> ClubEvents { get; set; } = new List<ClubEvent>();
    [InverseProperty("Club")]
    public virtual ICollection<ClubInfomation> ClubInfomations { get; set; } = new List<ClubInfomation>();

    [InverseProperty("Club")]
    public virtual ICollection<ClubLeader> ClubLeaders { get; set; } = new List<ClubLeader>();

    [InverseProperty("Club")]
    public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
    [InverseProperty("Club")]
    public virtual ICollection<Calendar> Calendars { get; set; } = new List<Calendar>();

    [ForeignKey("StyleId")]
    [InverseProperty("Clubs")]
    public virtual StyleClub Style { get; set; } = null!;

    [InverseProperty("Club")]
    public virtual ICollection<InvestorClub> InvestorClubs { get; set; } = new List<InvestorClub>();

    [InverseProperty("Club")]
    public virtual ICollection<News> News { get; set; } = new List<News>();
}
