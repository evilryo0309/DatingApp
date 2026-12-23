namespace API.Entities
{
    public class Message
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public AppUser? Sender { get; set; }
        public int RecipientId { get; set; }
        public AppUser? Recipient { get; set; }
        public string? Line { get; set; }
        public string Text { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
