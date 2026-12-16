using DocuMind.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DocuMind.API.Controllers;


[ApiController]
[Route("api/v1/documents")]
public class DocumentsController : ControllerBase
{
    private readonly DocumentIngestionService _service;
    private readonly EmbeddingProcessingService _embeddingProcessingService;
    public DocumentsController(DocumentIngestionService service, EmbeddingProcessingService embeddingProcessingService)
    {
        _service = service;
        _embeddingProcessingService = embeddingProcessingService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please upload a PDF.");

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only PDF files are supported.");

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("Maximum file size is 5 MB.");

        await using var stream = file.OpenReadStream();

        try
        {
            var document = await _service.IngestAsync(
                stream,
                Path.GetFileName(file.FileName),
                file.Length,
                cancellationToken);

            return Ok(new
            {
                document.Id,
                document.FileName,
                document.TotalPages,
                document.Status
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{documentId:guid}/generate-embeddings")]
    public async Task<IActionResult> GenerateEmbeddings(
    Guid documentId,
    CancellationToken cancellationToken)
    {
        await _embeddingProcessingService.ProcessAsync(
            documentId, cancellationToken);

        return Ok(new
        {
            Message = "Embeddings generated successfully."
        });
    }
}