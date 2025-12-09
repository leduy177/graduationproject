using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Models;

public partial class News
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int TypeId { get; set; }

    public int? ClubId { get; set; }

    public int? EventId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Club? Club { get; set; }


    [ForeignKey(nameof(CreatedBy))]
    [InverseProperty("News")]
    public virtual ClubAccount CreatedByNavigation { get; set; } = null!;

    public virtual Event? Event { get; set; }

    public virtual TypeOfNews Type { get; set; } = null!;
}
