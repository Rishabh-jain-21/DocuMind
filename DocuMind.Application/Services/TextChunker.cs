namespace DocuMind.Application.Services;

public class TextChunker
{
    public List<string> SplitText(
        string text,
        int chunkSize = 300,
        int overlap = 50)
    {
        var chunks = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
            return chunks;

        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(chunkSize, text.Length - start);

            var chunk = text.Substring(start, length);
            chunks.Add(chunk);

            start += chunkSize - overlap;
        }

        return chunks;
    }
}