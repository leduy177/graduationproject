using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Index("PersonId", Name = "IX_Students_PersonId")]
public partial class Student
{
    [Key]
    public int Id { get; set; }

    [Column("Student_no")]
    [StringLength(50)]
    public string StudentNo { get; set; } = null!;

    [StringLength(50)]
    public string? ClassName { get; set; }

    [Column("Intake_year")]
    public int? IntakeYear { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Level { get; set; }

    [Column("GPa")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Gpa { get; set; }

    [Column("Major_Id")]
    public int? MajorId { get; set; }

    public int PersonId { get; set; }

    [ForeignKey("PersonId")]
    [InverseProperty("Students")]
    public virtual Person Person { get; set; } = null!;
    
    [Column("Status")]
    public int Status { get; set; }


    [InverseProperty("Student")]
    public virtual ICollection<UserAccount> UserAccounts { get; set; } = new List<UserAccount>();
}
