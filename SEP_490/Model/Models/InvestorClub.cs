using System;
using System.Collections.Generic;

namespace Model.Models;

public partial class InvestorClub
{
    public int Id { get; set; }

    public int InvestorId { get; set; }

    public int ClubId { get; set; }

    public decimal? Amount { get; set; }

    public string? Note { get; set; }

    public DateTime InvestedAt { get; set; }

    public virtual Club Club { get; set; } = null!;

    public virtual Investor Investor { get; set; } = null!;
}
