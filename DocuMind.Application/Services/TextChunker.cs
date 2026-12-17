
namespace DocuMind.Application.Services;

public class TextChunker
{
    public List<string> SplitText(
        string text,
        int chunkSize = 800,
        int overlap = 100)
    {
        var chunks = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
            return chunks;

        var paragraphs = text
            .Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

        var currentChunk = new System.Text.StringBuilder();

        foreach (var paragraph in paragraphs)
        {
            if (currentChunk.Length > 0 &&
                currentChunk.Length + paragraph.Length + 1 > chunkSize)
            {
                chunks.Add(currentChunk.ToString());

                var previousText = currentChunk.ToString();
                var overlapText = previousText.Length > overlap
                    ? previousText[^overlap..]
                    : previousText;

                currentChunk.Clear();
                currentChunk.Append(overlapText).Append(' ');
            }

            if (currentChunk.Length + paragraph.Length > chunkSize)
            {
                var remaining = paragraph;

                while (remaining.Length > chunkSize)
                {
                    chunks.Add(remaining[..chunkSize]);
                    remaining = remaining[(chunkSize - overlap)..];
                }

                currentChunk.Clear();
                currentChunk.Append(remaining);
            }
            else
            {
                if (currentChunk.Length > 0)
                    currentChunk.Append(' ');

                currentChunk.Append(paragraph);
            }
        }

        if (currentChunk.Length > 0)
            chunks.Add(currentChunk.ToString());

        return chunks;
    }
}
