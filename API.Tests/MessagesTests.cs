using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace API.Tests
{
    public sealed class MessagesTests : IDisposable
    {
        private const string LineByNing = "我有六把傘，沒有一把是完整的。";

        private readonly TestApi _api = new();

        public void Dispose() => _api.Dispose();

        [Fact]
        public async Task A_first_message_that_answers_a_line_reaches_the_other_member()
        {
            var lin = await _api.SignIn("lin");
            var ning = await _api.SignIn("ning");

            var sent = await Send(lin, "ning", "我會修腳踏車，傘應該也可以。", LineByNing);

            Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
            var message = Assert.Single(await Read(ning, "api/messages/lin"));
            Assert.Equal("lin", message.GetProperty("sender").GetString());
            Assert.Equal(LineByNing, message.GetProperty("line").GetString());
            Assert.Equal("我會修腳踏車，傘應該也可以。", message.GetProperty("text").GetString());
        }

        [Theory]
        [InlineData(null, "第一封信要從對方寫的一句話接起。")]
        [InlineData("你好。", "對方沒有寫過這一句。")]
        public async Task A_first_message_without_one_of_their_lines_is_refused(string? line, string reason)
        {
            var lin = await _api.SignIn("lin");

            var sent = await Send(lin, "ning", "嗨", line);

            Assert.Equal(HttpStatusCode.BadRequest, sent.StatusCode);
            Assert.Equal(reason, await sent.Content.ReadAsStringAsync());
            Assert.Empty(await Read(lin, "api/messages/ning"));
        }

        [Fact]
        public async Task Both_members_write_freely_once_they_are_talking()
        {
            var lin = await _api.SignIn("lin");
            var ning = await _api.SignIn("ning");
            await Send(lin, "ning", "傘我修。", LineByNing);

            Assert.Equal(HttpStatusCode.Created, (await Send(ning, "lin", "真的嗎？")).StatusCode);
            Assert.Equal(HttpStatusCode.Created, (await Send(lin, "ning", "真的。")).StatusCode);

            var texts = (await Read(ning, "api/messages/lin")).Select(m => m.GetProperty("text").GetString());
            Assert.Equal(new[] { "傘我修。", "真的嗎？", "真的。" }, texts);
        }

        [Fact]
        public async Task A_conversation_with_one_member_does_not_open_one_with_another()
        {
            var lin = await _api.SignIn("lin");
            await Send(lin, "ning", "傘我修。", LineByNing);

            Assert.Equal(HttpStatusCode.BadRequest, (await Send(lin, "mai", "嗨")).StatusCode);
            Assert.Empty(await Read(await _api.SignIn("mai"), "api/messages"));
        }

        [Fact]
        public async Task The_inbox_shows_the_latest_message_of_each_conversation_newest_first()
        {
            var lin = await _api.SignIn("lin");
            var mai = await _api.SignIn("mai");
            await Send(lin, "ning", "傘我修。", LineByNing);
            await Send(mai, "lin", "我也常常拆開重來。", "兩個都常常要拆開重來。");
            await Send(lin, "ning", "六把都可以。");

            var inbox = await Read(lin, "api/messages");

            Assert.Equal(
                new[] { ("寧寧", "六把都可以。"), ("小滿", "我也常常拆開重來。") },
                inbox.Select(c => (
                    c.GetProperty("with").GetProperty("knownAs").GetString()!,
                    c.GetProperty("latest").GetProperty("text").GetString()!)));
            Assert.Equal("assets/portraits/ning.svg", inbox[0].GetProperty("with").GetProperty("photoUrl").GetString());
        }

        [Fact]
        public async Task A_message_says_when_it_was_sent_in_utc()
        {
            var lin = await _api.SignIn("lin");
            await Send(lin, "ning", "傘我修。", LineByNing);

            var sentAt = (await Read(lin, "api/messages/ning"))[0].GetProperty("sentAt").GetString()!;

            Assert.EndsWith("Z", sentAt);
            Assert.InRange(DateTimeOffset.Parse(sentAt), DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow);
        }

        [Theory]
        [InlineData("lin", "嗨", HttpStatusCode.BadRequest)]
        [InlineData("nobody", "嗨", HttpStatusCode.NotFound)]
        [InlineData("ning", "  ", HttpStatusCode.BadRequest)]
        public async Task A_message_needs_another_member_and_a_text(string to, string text, HttpStatusCode status)
        {
            var lin = await _api.SignIn("lin");

            Assert.Equal(status, (await Send(lin, to, text, LineByNing)).StatusCode);
        }

        [Fact]
        public async Task Reading_a_conversation_with_nobody_is_not_found()
        {
            var lin = await _api.SignIn("lin");

            Assert.Equal(HttpStatusCode.NotFound, (await lin.GetAsync("api/messages/nobody")).StatusCode);
        }

        [Fact]
        public async Task Messages_are_only_for_signed_in_members()
        {
            var visitor = _api.CreateClient();

            Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.GetAsync("api/messages")).StatusCode);
        }

        private static Task<HttpResponseMessage> Send(HttpClient from, string to, string text, string? line = null)
        {
            return from.PostAsJsonAsync($"api/messages/{to}", new { line, text });
        }

        private static async Task<List<JsonElement>> Read(HttpClient client, string url)
        {
            return (await client.GetFromJsonAsync<List<JsonElement>>(url))!;
        }
    }
}
