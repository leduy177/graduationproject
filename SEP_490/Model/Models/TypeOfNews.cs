using System;
using System.Collections.Generic;

namespace Model.Models;

public partial class TypeOfNews
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IsActive { get; set; }

    public virtual ICollection<News> News { get; set; } = new List<News>();
}
