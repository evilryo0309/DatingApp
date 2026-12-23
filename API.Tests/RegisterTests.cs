using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace API.Tests
{
    public sealed class RegisterTests : IDisposable
    {
        private readonly TestApi _api = new();

        public void Dispose() => _api.Dispose();

        [Fact]
        public async Task Another_member_can_answer_the_line_a_new_member_joined_with()
        {
            await Join(introduction: "我會做很難吃的布丁。");
            var lin = await _api.SignIn("lin");

            var member = await lin.GetFromJsonAsync<JsonElement>("api/users/pudding");
            Assert.Equal("布丁", member.GetProperty("knownAs").GetString());
            Assert.Equal("台東", member.GetProperty("city").GetString());

            var sent = await lin.PostAsJsonAsync("api/messages/pudding", new { line = "我會做很難吃的布丁。", text = "有多難吃？" });
            Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Joining_needs_a_line_about_yourself(string introduction)
        {
            Assert.Equal(HttpStatusCode.BadRequest, (await Join(introduction)).StatusCode);
        }

        [Theory]
        [InlineData(0, HttpStatusCode.OK)]
        [InlineData(1, HttpStatusCode.BadRequest)]
        public async Task Joining_needs_an_eighteenth_birthday(int daysToGo, HttpStatusCode status)
        {
            var birthday = DateTime.Today.AddYears(-18).AddDays(daysToGo);

            Assert.Equal(status, (await Join("我會做很難吃的布丁。", birthday)).StatusCode);
        }

        [Theory]
        [InlineData("Pudding")]
        [InlineData("pudding")]
        public async Task A_member_who_joined_with_a_capital_letter_signs_in(string typed)
        {
            await Join("我會做很難吃的布丁。", username: "Pudding");

            var signedIn = await _api.CreateClient().PostAsJsonAsync("api/account/login", new { username = typed, password = "secret" });

            Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
        }

        private Task<HttpResponseMessage> Join(string introduction, DateTime? dateOfBirth = null, string username = "pudding")
        {
            return _api.CreateClient().PostAsJsonAsync("api/account/register", new
            {
                username,
                password = "secret",
                knownAs = "布丁",
                city = "台東",
                dateOfBirth = dateOfBirth ?? new DateTime(1994, 5, 6),
                introduction
            });
        }
    }
}
