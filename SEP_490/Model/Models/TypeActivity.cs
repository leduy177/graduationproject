using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("TypeActivity")]
public partial class TypeActivity
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public int? IsActive { get; set; }
    public LevelApprove Level {  get; set; }



    [InverseProperty("Type")]
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
}

public enum LevelApprove
{
    club=1,
    school=2,
    group=3
}