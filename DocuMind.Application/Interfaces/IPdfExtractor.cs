namespace DocuMind.Application.Interfaces;

public interface IPdfTextExtractor
{
    Dictionary<int, string> ExtractText(Stream stream);
}