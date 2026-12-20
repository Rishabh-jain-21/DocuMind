using DocuMind.Domain.Entities;

namespace DocuMind.Application.Interfaces;

public interface IDocumentRepository
{
    Task AddAsync(Document document, CancellationToken cancellationToken = default);
    Task<List<Document>> GetAllDocumentsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<DocumentChunk>> GetChunksWithoutEmbeddingsAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task UpdateChunkEmbeddingAsync(Guid chunkId, Pgvector.Vector embedding, CancellationToken cancellationToken = default);
    Task<List<DocumentChunk>> SearchSimilarChunksAsync(Guid userId, Guid documentId, Pgvector.Vector queryEmbedding, int limit = 5, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(Guid documentId, string status, CancellationToken cancellationToken = default);
    Task<bool> ClaimDocumentForProcessingAsync(Guid documentId, CancellationToken cancellationToken = default);
}