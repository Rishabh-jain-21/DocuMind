using DocuMind.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace DocuMind.API.Controllers;


[ApiController]
[Route("api/v1/documents")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly DocumentIngestionService _service;
    private readonly EmbeddingProcessingService _embeddingProcessingService;
    private readonly DocumentQueryService _documentQueryService;
    public DocumentsController(DocumentIngestionService service, EmbeddingProcessingService embeddingProcessingService, DocumentQueryService documentQueryService)
    {
        _service = service;
        _embeddingProcessingService = embeddingProcessingService;
        _documentQueryService = documentQueryService;
    }

    [HttpPost("upload")]
    [EnableRateLimiting("UploadLimit")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        if (file == null || file.Length == 0)
            return BadRequest("Please upload a PDF.");

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only PDF files are supported.");

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("Maximum file size is 5 MB.");

        var header = new byte[5];

        await using var stream = file.OpenReadStream();

        // checking the signature of the file if it is pdf or not
        var bytesRead = await stream.ReadAsync(
            header,
            cancellationToken);

        if (bytesRead < 5 ||
            System.Text.Encoding.ASCII.GetString(header) != "%PDF-")
        {
            return BadRequest("Invalid PDF file.");
        }

        try
        {
            var document = await _service.IngestAsync(
                stream,
                Path.GetFileName(file.FileName),
                file.Length,
                userId,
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
    [EnableRateLimiting("EmbeddingLimit")]
    public async Task<IActionResult> GenerateEmbeddings(Guid documentId, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        var documents = await _documentQueryService.GetAllDocumentsAsync(userId, cancellationToken);

        var document = documents.FirstOrDefault(x => x.Id == documentId);

        if (document == null)
        {
            return NotFound(new
            {
                Message = "Document not found."
            });
        }

        if (document.Status == "Completed")
        {
            return Conflict(new
            {
                Message = "Embeddings have already been generated."
            });
        }

        if (document.Status == "Processing")
        {
            return Conflict(new
            {
                Message = "Document is already being processed."
            });
        }

        try
        {
            await _embeddingProcessingService.ProcessAsync(
                documentId,
                cancellationToken);

            return Ok("Embeddings generated successfully.");
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDocuments(
    CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        var documents = await _documentQueryService.GetAllDocumentsAsync(userId, 
            cancellationToken);

        return Ok(documents);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDocument(
     Guid id,
     CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        var deleted = await _documentQueryService.DeleteDocumentAsync(
            id,
            userId,
            cancellationToken);

        if (!deleted)
            return NotFound(new
            {
                message = "Document not found."
            });

        return NoContent();
    }


}