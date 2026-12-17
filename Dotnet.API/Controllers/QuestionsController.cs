
using DocuMind.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DocuMind.API.Controllers;

public class QuestionRequest
{
    public Guid DocumentId { get; set; }
    public string Question { get; set; } = string.Empty;
}

[ApiController]
[Route("api/v1/questions")]
public class QuestionsController : ControllerBase
{
    private readonly QuestionAnsweringService _service;

    public QuestionsController(QuestionAnsweringService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Ask(
        [FromBody] QuestionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Document ID and question are required.");
        }

        var response = await _service.AskAsync(
            request.DocumentId,
            request.Question,
            cancellationToken);

        return Ok(response);
    }
}
