using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Club
{
    public class ClubMemberDTO
    {
        public int ClubId { get; set; }
        public string ClubName { get; set; } = string.Empty;
        public string? FileImage { get; set; }
        public string? StyleName { get; set; }
        public bool IsActive { get; set; }
        public string? RoleInClub { get; set; } // => từ PostInClub.Name
    }
}
