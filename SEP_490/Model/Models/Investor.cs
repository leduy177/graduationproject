using System;
using System.Collections.Generic;

namespace Model.Models;

public partial class Investor
{
    public int Id { get; set; }

    public string SponsorName { get; set; } = null!;

    public string? Note { get; set; }

    public virtual ICollection<InvestorClub> InvestorClubs { get; set; } = new List<InvestorClub>();

    public virtual ICollection<InvestorEvent> InvestorEvents { get; set; } = new List<InvestorEvent>();
}
