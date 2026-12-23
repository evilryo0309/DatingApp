using System.Text.RegularExpressions;

namespace API.Domain
{
    public static class ProfileLines
    {
        private static readonly Regex AfterASentence = new(
            @"(?<=[。！？!?][」』）]?)(?![。！？!?」』）])|(?<=\.)\s+|[\r\n]+");

        public static string[] Of(string? text)
        {
            return AfterASentence.Split(text ?? "")
                .Select(line => line.Trim())
                .Where(line => line.Length > 0)
                .ToArray();
        }
    }
}
