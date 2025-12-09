using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("Log")]
[Index("UserAccountId", Name = "IX_Log_UserAccountId")]
public partial class Log
{
    [Key]
    public int Id { get; set; }

    public int UserAccountId { get; set; }

    [StringLength(100)]
    public string Action { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Timestamp { get; set; }

    [ForeignKey("UserAccountId")]
    [InverseProperty("Logs")]
    public virtual UserAccount UserAccount { get; set; } = null!;
}
