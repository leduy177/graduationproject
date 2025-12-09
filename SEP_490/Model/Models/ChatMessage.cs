using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models
{
    [Table("ChatMessage")]
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Session))]
        public int SessionId { get; set; }

        [ForeignKey(nameof(User))]
        public int? UserId { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; } = "user"; // user / assistant / system

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ChatSession Session { get; set; } = null!;
        public virtual UserAccount? User { get; set; }
    }
}
