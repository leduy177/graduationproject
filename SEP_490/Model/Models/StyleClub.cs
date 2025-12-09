using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("StyleClub")]
public partial class StyleClub
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
   
    public string Name { get; set; } = null!;

    public int IsActive { get; set; }

    [InverseProperty("Style")]
    public virtual ICollection<Club> Clubs { get; set; } = new List<Club>();
}
