using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoveOn.Models
{
    public class ChatRequest
    {
        [Key]
        public int ChatRequestId { get; set; }

        public string SenderId { get; set; }
        public string ReceiverId { get; set; }

        public DateTime RequestedAt { get; set; }
        public bool IsAccepted { get; set; }

        // Navigation
        public Chat Chat { get; set; }

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; }

        [ForeignKey(nameof(ReceiverId))]
        public User Receiver { get; set; }
    }
}
