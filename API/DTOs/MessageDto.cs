namespace API.DTOs
{
    public record MessageDto(int Id, string? Sender, string? Line, string Text, DateTime SentAt);
}
