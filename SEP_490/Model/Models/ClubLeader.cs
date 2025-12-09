using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("ClubLeader")]
public partial class ClubLeader
{
    [Key]
    public int Id { get; set; }

    public int ClubId { get; set; }

    public int ClubAccountId { get; set; }

    public int IsActive { get; set; }

    [ForeignKey("ClubId")]
    [InverseProperty("ClubLeaders")]
    public virtual Club Club { get; set; } = null!;

    [ForeignKey("ClubAccountId")]
    [InverseProperty("ClubLeaders")]
    public virtual ClubAccount ClubAccount { get; set; } = null!;
}
