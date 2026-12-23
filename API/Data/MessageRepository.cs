using API.DTOs;
using API.Entities;
using API.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class MessageRepository : IMessageRepository
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;

        public MessageRepository(DataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<bool> HaveTalkedAsync(AppUser one, AppUser other)
        {
            return Between(one, other).AnyAsync();
        }

        public async Task<MessageDto> AddAsync(Message message)
        {
            _context.Add(message);
            await _context.SaveChangesAsync();
            return ToDto(message);
        }

        public async Task<IEnumerable<MessageDto>> GetConversationAsync(AppUser one, AppUser other)
        {
            var messages = await Between(one, other).Include(m => m.Sender).OrderBy(m => m.Id).ToListAsync();
            return messages.Select(ToDto);
        }

        public async Task<IEnumerable<ConversationDto>> GetInboxAsync(AppUser member)
        {
            var latest = _context.Messages
                .Where(m => m.SenderId == member.Id || m.RecipientId == member.Id)
                .GroupBy(m => m.SenderId == member.Id ? m.RecipientId : m.SenderId)
                .Select(conversation => conversation.Max(m => m.Id));

            var messages = await _context.Messages
                .Where(m => latest.Contains(m.Id))
                .Include(m => m.Sender!.Photos)
                .Include(m => m.Recipient!.Photos)
                .OrderByDescending(m => m.Id)
                .ToListAsync();

            return messages.Select(m => new ConversationDto(
                _mapper.Map<MemberDto>(m.SenderId == member.Id ? m.Recipient : m.Sender), ToDto(m)));
        }

        private IQueryable<Message> Between(AppUser one, AppUser other)
        {
            return _context.Messages.Where(m =>
                (m.SenderId == one.Id && m.RecipientId == other.Id) ||
                (m.SenderId == other.Id && m.RecipientId == one.Id));
        }

        private static MessageDto ToDto(Message message)
        {
            return new MessageDto(message.Id, message.Sender?.UserName, message.Line, message.Text, message.SentAt);
        }
    }
}
