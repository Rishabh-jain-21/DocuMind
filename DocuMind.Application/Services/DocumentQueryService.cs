using DocuMind.Application.DTOs;
using DocuMind.Application.Interfaces;

namespace DocuMind.Application.Services;

public class DocumentQueryService
{
	private readonly IDocumentRepository _documentRepository;

	public DocumentQueryService(
		IDocumentRepository documentRepository)
	{
		_documentRepository = documentRepository;
	}

	public async Task<List<DocumentListItemDto>> GetAllDocumentsAsync(Guid userId, CancellationToken cancellationToken = default)
	{
		var documents = await _documentRepository.GetAllDocumentsAsync(userId, 
			cancellationToken);

		return documents.Select(document => new DocumentListItemDto
		{
			Id = document.Id,
			FileName = document.FileName,
			FileSize = document.FileSize,
			TotalPages = document.TotalPages,
			Status = document.Status,
			CreatedAt = document.CreatedAt
		}).ToList();
	}

    public async Task<bool> DeleteDocumentAsync(Guid documentId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _documentRepository.DeleteAsync(userId,
            documentId,
            cancellationToken);
    }
}