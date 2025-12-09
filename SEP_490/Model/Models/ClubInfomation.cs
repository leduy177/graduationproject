using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models
{
    [Table("ClubInfomation")]
    [Index("ClubId", Name = "IX_ClubInfomation_ClubId")]
    public class ClubInfomation
    {
        [Key]
        public int Id { get; set; }

        public string? Email { get; set; }

        public string? Facebook {get; set; }
        public string? Instagram { get; set; }
        public string? Link { get; set; }
        public int ClubId { get; set; }
        public string Description { get; set; }
        public int IsActive { get; set; }

        [ForeignKey("ClubId")]
        [InverseProperty("ClubInfomations")]
        public virtual Club Club { get; set; } = null!;
    }
}
