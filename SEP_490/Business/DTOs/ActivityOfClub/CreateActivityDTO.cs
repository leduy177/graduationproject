using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.ActivityOfClub
{
    public class CreateActivityDTO
    {
        public int ClubId { get; set; }
        public int? GroupId { get; set; }
        public string Title {  get; set; }
        public string? Description { get; set; }
        public int TypeId { get; set; }
        public string? MainImage { get; set; }
        public string? BackGround {  get; set; }

        public string? Address { get; set; }
        public DateOnly ActiveDate { get; set; }
        public DateOnly EndDate { get; set; }

        public List<DocumentDTO> Documents { get; set; }

    }
}
