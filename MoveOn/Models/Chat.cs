
namespace MoveOn.Models
{
    public class Chat
    {
        [Key]
        public int ChatId { get; set; }

        public string User1Id { get; set; }
        public string User2Id { get; set; }

        public DateTime StartedAt { get; set; }

        public int ChatRequestId { get; set; }

        [ForeignKey(nameof(User1Id))]
        public User User1 { get; set; }

        [ForeignKey(nameof(User2Id))]
        public User User2 { get; set; }

        public ChatRequest ChatRequest { get; set; }

        public ICollection<Message> Messages { get; set; }
    }
}
