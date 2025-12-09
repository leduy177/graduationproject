using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.AssignTask
{
    public class AssignTaskToMemberDTO
    {
        public int AccountId { get; set; }
        public int? DetailId { get; set;}
        public int? GroupTaskId {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }

    }
}
