using System.Net;
using Xunit;

namespace API.Tests
{
    public sealed class BuggyTests : IDisposable
    {
        private readonly TestApi _api = new();

        public void Dispose() => _api.Dispose();

        [Theory]
        [InlineData("bad-request", HttpStatusCode.BadRequest)]
        [InlineData("auth", HttpStatusCode.Unauthorized)]
        [InlineData("not-found", HttpStatusCode.NotFound)]
        [InlineData("server-error", HttpStatusCode.InternalServerError)]
        public async Task A_signed_in_member_gets_the_error_the_button_names(string error, HttpStatusCode status)
        {
            var lin = await _api.SignIn("lin");

            Assert.Equal(status, (await lin.GetAsync($"api/buggy/{error}")).StatusCode);
        }
    }
}
