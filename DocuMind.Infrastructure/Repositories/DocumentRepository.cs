using DocuMind.Application.Interfaces;
using DocuMind.Domain.Entities;
using DocuMind.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;
namespace DocuMind.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        _context.Documents.Add(document);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<DocumentChunk>> GetChunksWithoutEmbeddingsAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        return await _context.DocumentChunks
            .Where(x => x.DocumentId == documentId && x.Embedding == null)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateChunkEmbeddingAsync(Guid chunkId, Pgvector.Vector embedding, CancellationToken cancellationToken = default)
    {
        var chunk = await _context.DocumentChunks
            .FirstOrDefaultAsync(
                x => x.Id == chunkId,
                cancellationToken);

        if (chunk == null)
            throw new InvalidOperationException("Document chunk not found.");

        chunk.Embedding = embedding;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<DocumentChunk>> SearchSimilarChunksAsync(
    Guid userId,
    Guid documentId,
    Pgvector.Vector queryEmbedding,
    int limit = 5,
    CancellationToken cancellationToken = default)
    {
        return await _context.DocumentChunks
            .Where(x =>
                x.DocumentId == documentId &&
                x.Document.UserId == userId &&
                x.Embedding != null)
            .OrderBy(x => x.Embedding!.CosineDistance(queryEmbedding))
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Document>> GetAllDocumentsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var documents = await _context.Documents
            .Where(doc => doc.UserId == userId)
            .ToListAsync(cancellationToken);

        return documents;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid documentId, CancellationToken cancellationToken = default)
    {
        var document = await _context.Documents
            .Include(x => x.Chunks)
            .FirstOrDefaultAsync(
                x => x.Id == documentId && x.UserId == userId,
                cancellationToken);

        if (document == null)
            return false;

        _context.Documents.Remove(document);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UpdateStatusAsync(Guid documentId, string status, CancellationToken cancellationToken = default)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(
                x => x.Id == documentId,
                cancellationToken);

        if (document == null)
            return false;

        document.Status = status;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ClaimDocumentForProcessingAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var affectedRows = await _context.Documents
            .Where(x => x.Id == documentId &&
                        x.Status == "Uploaded")
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    "Processing"),
                cancellationToken);

        return affectedRows == 1;
    }
}