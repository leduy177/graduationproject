using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models
{
    public class ChatRequest
    {
        public int? UserId { get; set; }
        public int SessionId { get; set; } 
        public string Question { get; set; } = string.Empty;
    }
}
