using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Models;

[Table("Evaluation")]
[Index("ActivityId", Name = "IX_Evaluation_ActivityId")]
[Index("EvaluatorId", Name = "IX_Evaluation_EvaluatorId")]
[Index("MemberId", Name = "IX_Evaluation_MemberId")]
public partial class Evaluation
{
    [Key]
    public int Id { get; set; }

    public int ActivityId { get; set; }

    public int EvaluatorId { get; set; }

    public int MemberId { get; set; }

    [Column(TypeName = "decimal(3, 1)")]
    public decimal Score { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ActivityId")]
    [InverseProperty("Evaluations")]
    public virtual MemberAction Activity { get; set; } = null!;

    [ForeignKey("EvaluatorId")]
    [InverseProperty("EvaluationEvaluators")]
    public virtual ClubAccount Evaluator { get; set; } = null!;

    [ForeignKey("MemberId")]
    [InverseProperty("EvaluationMembers")]
    public virtual ClubAccount Member { get; set; } = null!;
}
