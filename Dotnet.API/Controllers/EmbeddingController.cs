using DocuMind.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocuMind.API.Controllers;

[ApiController]
[Route("api/v1/embeddings")]
public class EmbeddingController : ControllerBase
{
    private readonly IEmbeddingService _embeddingService;

    public EmbeddingController(IEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    [HttpPost("test")]
    public async Task<IActionResult> Test(
        [FromBody] string text,
        CancellationToken cancellationToken)
    {
        var embedding = await _embeddingService
            .GenerateEmbeddingAsync(text, cancellationToken);

        return Ok(new
        {
            Dimensions = embedding.Length,
            SampleValues = embedding.Take(5)
        });
    }
}