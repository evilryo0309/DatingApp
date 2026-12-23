using API.DTOs;
using API.Entities;

namespace API.Interfaces
{
    public interface IMessageRepository
    {
        Task<bool> HaveTalkedAsync(AppUser one, AppUser other);
        Task<MessageDto> AddAsync(Message message);
        Task<IEnumerable<MessageDto>> GetConversationAsync(AppUser one, AppUser other);
        Task<IEnumerable<ConversationDto>> GetInboxAsync(AppUser member);
    }
}
