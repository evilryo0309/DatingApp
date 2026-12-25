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

        [Fact]
        public async Task A_refused_join_says_what_is_wrong_with_each_field()
        {
            Assert.Equal(
                new[] { "住的地方不能空白。", "密碼不能空白。", "帳號不能空白。", "生日不能空白。", "稱呼不能空白。", "要寫一句話，別人才能接。" }.ToHashSet(),
                await Reasons("register", new { username = " ", city = " ", introduction = " " }));

            var tooLong = await Reasons("register", new { password = "123", knownAs = new string('冰', 21) });
            Assert.Contains("密碼要四到八個字。", tooLong);
            Assert.Contains("稱呼最多二十個字。", tooLong);
        }

        [Fact]
        public async Task A_refused_sign_in_says_which_field_is_blank()
        {
            Assert.Equal(
                new[] { "帳號不能空白。", "密碼不能空白。" }.ToHashSet(),
                await Reasons("login", new { username = " ", password = " " }));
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

        [Fact]
        public async Task Two_joins_at_the_same_moment_make_one_member()
        {
            var visitor = _api.CreateClient();
            for (var round = 0; round < 10; round++)
            {
                var username = $"pudding{round}";
                var joins = await Task.WhenAll(Enumerable.Range(0, 4)
                    .Select(_ => Task.Run(() => Join("我會做很難吃的布丁。", username: username))));

                Assert.Single(joins, join => join.StatusCode == HttpStatusCode.OK);
                foreach (var refused in joins.Where(join => join.StatusCode != HttpStatusCode.OK))
                {
                    Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
                    Assert.Equal("這個帳號有人用了。", await refused.Content.ReadAsStringAsync());
                }

                var signedIn = await visitor.PostAsJsonAsync("api/account/login", new { username, password = "secret" });
                Assert.Equal(HttpStatusCode.OK, signedIn.StatusCode);
            }
        }

        [Theory]
        [InlineData("ning?x")]
        [InlineData("ning#x")]
        [InlineData("ning/x")]
        [InlineData("ning ")]
        [InlineData("..")]
        public async Task A_username_that_points_at_another_address_is_refused(string username)
        {
            var refused = await Join("我會做很難吃的布丁。", username: username);

            Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
            Assert.Contains("帳號只能用文字、數字、_ 和 -。", (await refused.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("errors").GetProperty("Username").EnumerateArray().Select(reason => reason.GetString()));
        }

        [Theory]
        [InlineData("布丁")]
        [InlineData("pudding_94-a")]
        public async Task A_username_of_letters_digits_and_dashes_opens_its_own_page(string username)
        {
            await Join("我會做很難吃的布丁。", username: username);
            var lin = await _api.SignIn("lin");

            var member = await lin.GetFromJsonAsync<JsonElement>($"api/users/{username}");

            Assert.Equal(username, member.GetProperty("username").GetString());
        }

        private async Task<HashSet<string>> Reasons(string form, object fields)
        {
            var refused = await _api.CreateClient().PostAsJsonAsync($"api/account/{form}", fields);
            Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
            var errors = (await refused.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("errors");
            return errors.EnumerateObject().SelectMany(field => field.Value.EnumerateArray()).Select(reason => reason.GetString()!).ToHashSet();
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
