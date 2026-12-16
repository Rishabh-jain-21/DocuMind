//What does this do?
//- Opens an uploaded PDF.
//- Reads each page individually.
//- Extracts text.
//- Preserves page numbers for future AI citations.

using UglyToad.PdfPig;

namespace DocuMind.Infrastructure.Pdf;

using DocuMind.Application.Interfaces;

public class PdfTextExtractor : IPdfTextExtractor
{
    public Dictionary<int, string> ExtractText(Stream stream)
    {
        var result = new Dictionary<int, string>();

        using var document = PdfDocument.Open(stream);

        foreach (var page in document.GetPages())
        {
            result[page.Number] = page.Text;
        }

        return result;
    }
}
