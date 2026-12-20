using DocuMind.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace DocuMind.API.Controllers;

public class SearchRequest
{
    public Guid DocumentId { get; set; }
    public string Question { get; set; } = string.Empty;
}

[ApiController]
[Authorize]
[EnableRateLimiting("SearchLimit")]
[Route("api/v1/search")]

public class SearchController : ControllerBase
{
    private readonly SemanticSearchService _searchService;

    public SearchController(SemanticSearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpPost]
    public async Task<IActionResult> Search(
    [FromBody] SearchRequest request,
    CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim.Value);

        if (request.DocumentId == Guid.Empty ||
            string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Document ID and question are required.");

        var chunks = await _searchService.SearchAsync(
            userId,
            request.DocumentId,
            request.Question,
            cancellationToken);

        return Ok(chunks.Select(x => new
        {
            x.Content,
            x.PageNumber,
            x.DocumentId
        }));
    }
}
