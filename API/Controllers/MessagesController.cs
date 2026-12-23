using System.Security.Claims;
using API.Domain;
using API.DTOs;
using API.Entities;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    public class MessagesController : BaseApiController
    {
        private static readonly Dictionary<Refusal, string> Reasons = new()
        {
            [Refusal.NeedsALine] = "第一封信要從對方寫的一句話接起。",
            [Refusal.NotTheirLine] = "對方沒有寫過這一句。"
        };

        private readonly IUserRepository _users;
        private readonly IMessageRepository _messages;

        public MessagesController(IUserRepository users, IMessageRepository messages)
        {
            _users = users;
            _messages = messages;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConversationDto>>> GetInbox()
        {
            var me = await GetMe();
            if (me is null) return Unauthorized();

            return Ok(await _messages.GetInboxAsync(me));
        }

        [HttpGet("{username}")]
        public async Task<ActionResult<IEnumerable<MessageDto>>> GetConversation(string username)
        {
            var me = await GetMe();
            if (me is null) return Unauthorized();
            var them = await _users.GetUserByUsernameAsync(username);
            if (them is null) return NotFound();

            return Ok(await _messages.GetConversationAsync(me, them));
        }

        [HttpPost("{username}")]
        public async Task<ActionResult<MessageDto>> Send(string username, SendMessageDto message)
        {
            var me = await GetMe();
            if (me is null) return Unauthorized();
            var them = await _users.GetUserByUsernameAsync(username);
            if (them is null) return NotFound();
            if (them.Id == me.Id) return BadRequest("這是你自己。");

            var theirLines = new[] { them.Introduction, them.LookingFor, them.Interests }.SelectMany(ProfileLines.Of).ToArray();
            var refusal = new Conversation(await _messages.HaveTalkedAsync(me, them), theirLines).Refuse(message.Line);
            if (refusal is not null) return BadRequest(Reasons[refusal.Value]);

            var sent = await _messages.AddAsync(
                new Message { Sender = me, Recipient = them, Line = message.Line, Text = message.Text });
            return CreatedAtAction(nameof(GetConversation), new { username }, sent);
        }

        private Task<AppUser> GetMe()
        {
            return _users.GetUserByUsernameAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }
    }
}
