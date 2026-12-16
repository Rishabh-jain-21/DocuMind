using DocuMind.Application.Interfaces;
using Pgvector;

namespace DocuMind.Application.Services;

public class EmbeddingProcessingService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentRepository _repository;

    public EmbeddingProcessingService(
        IEmbeddingService embeddingService,
        IDocumentRepository repository)
    {
        _embeddingService = embeddingService;
        _repository = repository;
    }

    public async Task ProcessAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var chunks = await _repository
            .GetChunksWithoutEmbeddingsAsync(
                documentId, cancellationToken);

        foreach (var chunk in chunks)
        {
            var values = await _embeddingService
                .GenerateEmbeddingAsync(
                    chunk.Content, cancellationToken);

            var vector = new Vector(values);

            await _repository.UpdateChunkEmbeddingAsync(
                chunk.Id, vector, cancellationToken);
        }
    }
}