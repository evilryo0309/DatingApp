using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace API.Tests
{
    public sealed class MembersTests : IDisposable
    {
        private readonly TestApi _api = new();

        public void Dispose() => _api.Dispose();

        [Fact]
        public async Task Every_sample_member_has_a_drawn_picture_and_lines_to_answer()
        {
            var lin = await _api.SignIn("lin");

            var members = (await lin.GetFromJsonAsync<List<JsonElement>>("api/users"))!;

            Assert.Equal(10, members.Count);
            Assert.All(members, member =>
            {
                Assert.Matches("^assets/portraits/[a-z]+\\.svg$", member.GetProperty("photoUrl").GetString());
                Assert.NotEmpty(member.GetProperty("introduction").EnumerateArray());
            });
        }

        [Fact]
        public async Task A_profile_comes_cut_into_lines()
        {
            var lin = await _api.SignIn("lin");

            var ning = await lin.GetFromJsonAsync<JsonElement>("api/users/ning");

            Assert.Equal(new[] { "我畫雨天，所以搬來基隆。", "我有六把傘，沒有一把是完整的。" }, Lines(ning, "introduction"));
            Assert.Equal(new[] { "希望你走路不快。" }, Lines(ning, "lookingFor"));
            Assert.Equal(new[] { "用雨水調顏料，乾掉以後看起來都一樣。" }, Lines(ning, "interests"));
        }

        [Fact]
        public async Task An_unknown_member_is_not_found()
        {
            var lin = await _api.SignIn("lin");

            Assert.Equal(HttpStatusCode.NotFound, (await lin.GetAsync("api/users/nobody")).StatusCode);
        }

        private static IEnumerable<string?> Lines(JsonElement member, string part)
        {
            return member.GetProperty(part).EnumerateArray().Select(line => line.GetString());
        }
    }
}
