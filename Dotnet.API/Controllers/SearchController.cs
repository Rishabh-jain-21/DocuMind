using DocuMind.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DocuMind.API.Controllers;

[ApiController]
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
        [FromBody] string question,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
            return BadRequest("Question is required.");

        var chunks = await _searchService.SearchAsync(
            question, cancellationToken);

        return Ok(chunks.Select(x => new
        {
            x.Content,
            x.PageNumber,
            x.DocumentId
        }));
    }
}