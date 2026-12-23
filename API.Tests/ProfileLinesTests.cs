using API.Domain;
using Xunit;

namespace API.Tests
{
    public class ProfileLinesTests
    {
        [Theory]
        [InlineData("第一張椅子還會搖。我把它留著！你要坐嗎？", new[] { "第一張椅子還會搖。", "我把它留著！", "你要坐嗎？" })]
        [InlineData("我會回答：「在左手邊。」然後指給他看。", new[] { "我會回答：「在左手邊。」", "然後指給他看。" })]
        [InlineData("真的嗎！？真的。", new[] { "真的嗎！？", "真的。" })]
        [InlineData("I run 3.5 km. Slowly.", new[] { "I run 3.5 km.", "Slowly." })]
        [InlineData("第一行\r\n\r\n  第二行  ", new[] { "第一行", "第二行" })]
        [InlineData("沒有句號也算一句", new[] { "沒有句號也算一句" })]
        public void Cuts_a_text_after_each_sentence(string text, string[] lines)
        {
            Assert.Equal(lines, ProfileLines.Of(text));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" \n ")]
        public void Finds_no_line_in_an_empty_text(string? text)
        {
            Assert.Empty(ProfileLines.Of(text));
        }
    }
}
