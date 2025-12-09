using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.ActivityOfClub
{
    public class CreateActivityDetailDTO
    {
        public int ActivityId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<DocumentDTO> Documents { get; set; }
    }
}
