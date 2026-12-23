using API.Domain;
using Xunit;

namespace API.Tests
{
    public class ConversationTests
    {
        private static readonly string[] TheirLines = { "我有六把傘。", "希望你走路不快。" };

        [Fact]
        public void The_first_message_needs_a_line()
        {
            Assert.Equal(Refusal.NeedsALine, new Conversation(Started: false, TheirLines).Refuse(null));
        }

        [Fact]
        public void The_first_message_can_answer_any_line_they_wrote()
        {
            Assert.Null(new Conversation(Started: false, TheirLines).Refuse("希望你走路不快。"));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void A_line_they_never_wrote_is_refused(bool started)
        {
            Assert.Equal(Refusal.NotTheirLine, new Conversation(started, TheirLines).Refuse("你好。"));
        }

        [Fact]
        public void Once_started_a_message_needs_no_line()
        {
            Assert.Null(new Conversation(Started: true, TheirLines).Refuse(null));
        }
    }
}
