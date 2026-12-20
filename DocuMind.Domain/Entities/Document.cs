
namespace DocuMind.Domain.Entities;

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid WorkspaceId { get; set; }

    public Guid UserId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public int TotalPages { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<DocumentChunk> Chunks { get; set; }
    = new List<DocumentChunk>();
}
