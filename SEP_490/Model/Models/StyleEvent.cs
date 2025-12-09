using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("StyleEvent")]
public partial class StyleEvent
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public int IsActive { get; set; }

    [InverseProperty("StyleEvent")]
    public virtual ICollection<Event> Events { get; set; } = new List<Event>();
}
