using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ViewModel
{
    public sealed class RegistrationStatusVM
    {
        public int RegistrationId { get; set; }
        public int RegisTypeId { get; set; }
        public int Status { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
