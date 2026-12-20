
using DocuMind.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace DocuMind.API.Controllers;

public class QuestionRequest
{
    [Required]
    public Guid DocumentId { get; set; }

    [Required]
    [MinLength(3)]
    [MaxLength(1000)]
    public string Question { get; set; } = string.Empty;
}

[ApiController]
[EnableRateLimiting("QuestionLimit")]
[Authorize]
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
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        if (request.DocumentId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Document ID and question are required.");
        }

        var response = await _service.AskAsync(
            userId,
            request.DocumentId,
            request.Question,
            cancellationToken);

        return Ok(response);
    }
}
