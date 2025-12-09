using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("persons")]
public partial class Person
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("full_name")]
    [StringLength(255)]
    public string FullName { get; set; }

    [Column("dob")]
    public DateOnly Dob { get; set; }
    
    [Column("CitizenId ")]
    [StringLength(15)]
    public string CitizenId { get; set; }

    [Column("gender")]
    [StringLength(20)]
    public string Gender { get; set; }

    [Column("email")]
    [StringLength(255)]
    public string? Email { get; set; }

    [Column("phone")]
    [StringLength(30)]
    public string Phone { get; set; }

    [Column("address")]
    [StringLength(500)]
    public string Address { get; set; }

    [Column("status")]
    
    public int Status { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Person")]
    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();

    [InverseProperty("Person")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
