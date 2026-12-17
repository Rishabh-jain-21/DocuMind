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

	public async Task<List<DocumentListItemDto>> GetAllDocumentsAsync(
		CancellationToken cancellationToken = default)
	{
		var documents = await _documentRepository.GetAllDocumentsAsync(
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

    public async Task<bool> DeleteDocumentAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        return await _documentRepository.DeleteAsync(
            documentId,
            cancellationToken);
    }
}