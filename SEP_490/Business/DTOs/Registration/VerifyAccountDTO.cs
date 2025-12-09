using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.Registration
{
    public class VerifyAccountDTO
    {
        public string StudentNo { get; set; } = null!;
        public string Email { get; set; }
       // public string CitizenId { get; set; }

    }
}
