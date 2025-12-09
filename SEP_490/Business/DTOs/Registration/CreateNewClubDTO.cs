using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Registration
{
    public class CreateNewClubDTO
    {
        public int StyleClubId { get; set; }
        public string NewClubName { get; set; }
        public string EstablishmentReason { get; set; }

    }
}
