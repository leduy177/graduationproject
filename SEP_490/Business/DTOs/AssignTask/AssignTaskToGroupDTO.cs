using Business.DTOs.ActivityOfClub;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.AssignTask
{
    public class AssignTaskToGroupDTO
    {
        public int? ActiveId { get; set; }
        public int? EventId { get; set; }
        public int GroupId { get; set; }
        
        public DateTime? DeadLine {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public List<DocumentDTO>? Documents { get; set; }
    }
}
