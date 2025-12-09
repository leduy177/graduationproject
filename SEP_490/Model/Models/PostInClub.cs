using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("PostInClub")]
public partial class PostInClub
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public int IsActive { get; set; }

    [InverseProperty("ClubPost")]
    public virtual ICollection<ClubAccount> ClubAccounts { get; set; } = new List<ClubAccount>();
}
