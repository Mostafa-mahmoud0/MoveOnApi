
namespace MoveOn.Models
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        public int ChatId { get; set; }
        public string SenderId { get; set; }

        public string Content { get; set; }
        public DateTime SentAt { get; set; }

        // Navigation
        [ForeignKey(nameof(ChatId))]
        public Chat Chat { get; set; }

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; }
    }
}
