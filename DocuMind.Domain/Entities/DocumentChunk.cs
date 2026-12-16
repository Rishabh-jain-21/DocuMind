using Pgvector;
using System.Numerics;

namespace DocuMind.Domain.Entities;

public class DocumentChunk
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DocumentId { get; set; }
    public int ChunkIndex { get; set; }
    public int PageNumber { get; set; }
    public string Content { get; set; } = string.Empty;
    public Document Document { get; set; } = null!;
    public Pgvector.Vector? Embedding { get; set; }
}