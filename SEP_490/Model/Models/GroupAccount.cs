using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("GroupAccount")]
[Index("ClubAccountId", Name = "IX_GroupAccount_ClubAccountId")]
[Index("GroupId", Name = "IX_GroupAccount_GroupId")]
public partial class GroupAccount
{
    [Key]
    public int Id { get; set; }

    public int ClubAccountId { get; set; }

    public int GroupId { get; set; }

    public int IsActive { get; set; }

    [ForeignKey("ClubAccountId")]
    [InverseProperty("GroupAccounts")]
    public virtual ClubAccount ClubAccount { get; set; } = null!;

    [ForeignKey("GroupId")]
    [InverseProperty("GroupAccounts")]
    public virtual Group Group { get; set; } = null!;
}
