using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Registration
{
    public class JoinToClubDTO
    {
       // public int UserAccountId { get; set; }
        public int ClubId { get; set; }
        public int GroupId { get; set; }

        public string? Motivation { get; set; }


    }
}
