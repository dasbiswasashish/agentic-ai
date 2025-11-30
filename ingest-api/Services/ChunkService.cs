public class ChunkService
{
    public List<string> Split(string text, int maxTokens)
    {
        var words = text.Split(' ');
        var chunks = new List<string>();

        var current = new List<string>();
        foreach (var w in words)
        {
            current.Add(w);
            if (current.Count >= maxTokens)
            {
                chunks.Add(string.Join(" ", current));
                current.Clear();
            }
        }

        if (current.Any())
            chunks.Add(string.Join(" ", current));

        return chunks;
    }
}