namespace API.Domain
{
    public enum Refusal
    {
        NeedsALine,
        NotTheirLine
    }

    /// <summary>Two members start talking when one answers a line the other wrote. After that, both write freely.</summary>
    public record Conversation(bool Started, IReadOnlyCollection<string> TheirLines)
    {
        public Refusal? Refuse(string? line)
        {
            if (line is null) return Started ? null : Refusal.NeedsALine;

            return TheirLines.Contains(line) ? null : Refusal.NotTheirLine;
        }
    }
}
