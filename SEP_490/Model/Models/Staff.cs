using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Index("PersonId", Name = "IX_Staff_person_id")]
public partial class Staff
{
    [Key]
    [Column("staff_id")]
    public int StaffId { get; set; }

    [Column("staff_no")]
    [StringLength(30)]
    public string StaffNo { get; set; } = null!;

    [Column("title")]
    [StringLength(50)]
    public string? Title { get; set; }

    [Column("position")]
    [StringLength(100)]
    public string? Position { get; set; }

    [Column("hire_date")]
    public DateOnly? HireDate { get; set; }

    [Column("contract_type")]
    [StringLength(50)]
    public string ContractType { get; set; } = null!;

    [Column("person_id")]
    public int PersonId { get; set; }

    [ForeignKey("PersonId")]
    [InverseProperty("Staff")]
    public virtual Person Person { get; set; } = null!;

    [InverseProperty("Staff")]
    public virtual ICollection<UserAccount> UserAccounts { get; set; } = new List<UserAccount>();
}
