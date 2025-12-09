using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Model.Models;

[Table("Registration")]
[Index("RegisTypeId", Name = "IX_Registration_RegisTypeId")]
[Index("UserAccountId", Name = "IX_Registration_UserAccountId")]
public partial class Registration
{
    [Key]
    public int Id { get; set; }

    public int UserAccountId { get; set; }

    public int RegisTypeId { get; set; }

    public DateOnly StartDate { get; set; }

    public int? ClubId { get; set; }
    public int? GroupId { get; set; }

    [Unicode(true)]
    public string? Motivation {get; set; } // Lý do liên quan tới việc tạo đơn đó 

    [Unicode(true)]
    public string? NewClubName { get; set; }

    public int? StyleId { get; set; }
    public int? ActivityId { get; set; }
    public int? EventId { get; set; }

    public int Status { get; set; } = 1;// Trạng thái mặc định 1 là pending , 0 là trạng thái Reject

    [InverseProperty("Restration")]
    public virtual ICollection<Approval> Approvals { get; set; } = new List<Approval>();

    [ForeignKey("RegisTypeId")]
    [InverseProperty("Registrations")]
    public virtual RegistrationType RegisType { get; set; } = null!;

    [ForeignKey("ActivityId")]
    [InverseProperty("Registrations")]
    public virtual Activity Activity { get; set; } = null!;

    [ForeignKey("EventId")]
    [InverseProperty("Registrations")]
    public virtual Event Event { get; set; } = null!;

    [ForeignKey("UserAccountId")]
    [InverseProperty("Registrations")]
    public virtual UserAccount UserAccount { get; set; } = null!;
}
