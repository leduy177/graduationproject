using System;
using System.Collections.Generic;

namespace Model.Models;

public partial class InvestorEvent
{
    public int Id { get; set; }

    public int InvestorId { get; set; }

    public int EventId { get; set; }

    public decimal? Amount { get; set; }

    public string? Note { get; set; }

    public DateTime InvestedAt { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual Investor Investor { get; set; } = null!;
}
