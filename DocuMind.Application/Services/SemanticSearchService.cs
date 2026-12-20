using DocuMind.Application.Interfaces;
using DocuMind.Domain.Entities;
using Pgvector;

namespace DocuMind.Application.Services;

public class SemanticSearchService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentRepository _repository;

    public SemanticSearchService(
        IEmbeddingService embeddingService,
        IDocumentRepository repository)
    {
        _embeddingService = embeddingService;
        _repository = repository;
    }

    public async Task<List<DocumentChunk>> SearchAsync(
        Guid userId,
        Guid documentId,
        string question,
        CancellationToken cancellationToken = default)
    {
        var values = await _embeddingService.GenerateEmbeddingAsync(
            question, cancellationToken);

        var queryVector = new Vector(values);

        return await _repository.SearchSimilarChunksAsync(
            userId,
            documentId,
            queryVector,
            3,
            cancellationToken);
    }
}