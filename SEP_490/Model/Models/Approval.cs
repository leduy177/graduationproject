using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("Approval")]
[Index("RestrationId", Name = "IX_Approval_RestrationId")]
public partial class Approval
{
    [Key]
    public int Id { get; set; }

    public int RestrationId { get; set; }

    public int ApproveBy { get; set; }

    public DateOnly ApproveAt { get; set; }

    public int? Status { get; set; }

    [StringLength(100)]
    public string? Note { get; set; }

    [ForeignKey(nameof(RestrationId))]
    [InverseProperty(nameof(Registration.Approvals))]
    public virtual Registration Restration { get; set; } = null!;

    /*[ForeignKey("RestrationId")]
    [InverseProperty("Approvals")]*/
    [ForeignKey(nameof(ApproveBy))]
    public virtual UserAccount RestrationNavigation { get; set; } = null!;
}
