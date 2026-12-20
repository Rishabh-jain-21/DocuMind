using DocuMind.Application.Interfaces;
using DocuMind.Domain.Entities;

namespace DocuMind.Application.Services;


public class DocumentIngestionService
{
    private readonly TextChunker _textChunker;
    private readonly IPdfTextExtractor _extractor;
    private readonly IDocumentRepository _repository;

    public DocumentIngestionService(
        IPdfTextExtractor extractor,
        IDocumentRepository repository,
        TextChunker textChunker)
    {
        _extractor = extractor;
        _repository = repository;
        _textChunker = textChunker;
    }

    public async Task<Document> IngestAsync(
        Stream stream,
        string fileName,
        long fileSize,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var pages = _extractor.ExtractText(stream);

        if (pages.Count == 0 ||
            pages.Values.All(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException(
                "No readable text found in PDF.");
        }

        var document = new Document
        {
            FileName = fileName,
            FileSize = fileSize,
            TotalPages = pages.Count,
            UserId = userId,
            Status = "Uploaded"
        };

        //var chunks = pages
        //    .Where(page => !string.IsNullOrWhiteSpace(page.Value))
        //    .Select((page, index) => new DocumentChunk
        //    {
        //        DocumentId = document.Id,
        //        ChunkIndex = index,
        //        PageNumber = page.Key,
        //        Content = page.Value
        //    });

        //foreach (var chunk in chunks)
        //    document.Chunks.Add(chunk);

        var chunks = new List<DocumentChunk>();
        int chunkIndex = 0;

        foreach (var page in pages)
        {
            var textChunks = _textChunker.SplitText(page.Value);

            foreach (var text in textChunks)
            {
                chunks.Add(new DocumentChunk
                {
                    DocumentId = document.Id,
                    ChunkIndex = chunkIndex++,
                    PageNumber = page.Key,
                    Content = text
                });
            }
        }

        document.Chunks = chunks;

        await _repository.AddAsync(document, cancellationToken);

        return document;
    }
}