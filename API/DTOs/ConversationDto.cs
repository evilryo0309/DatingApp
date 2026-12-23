namespace API.DTOs
{
    public record ConversationDto(MemberDto With, MessageDto Latest);
}
