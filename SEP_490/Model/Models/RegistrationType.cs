using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("RegistrationType")]
public partial class RegistrationType
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public int IsActive { get; set; }

    [InverseProperty("RegisType")]
    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
