
using DocuMind.Application.DTOs;
using DocuMind.Application.Interfaces;

namespace DocuMind.Application.Services;

public class QuestionAnsweringService
{
    private readonly SemanticSearchService _semanticSearchService;
    private readonly IAnswerGenerationService _answerGenerationService;

    public QuestionAnsweringService(
        SemanticSearchService semanticSearchService,
        IAnswerGenerationService answerGenerationService)
    {
        _semanticSearchService = semanticSearchService;
        _answerGenerationService = answerGenerationService;
    }

    public async Task<QuestionAnswerResponse> AskAsync(
    Guid userId,
    Guid documentId,
    string question,
    CancellationToken cancellationToken = default)
    {
        var chunks = await _semanticSearchService.SearchAsync(
            userId,
            documentId,
            question,
            cancellationToken);

        if (chunks.Count == 0)
        {
            return new QuestionAnswerResponse
            {
                Answer = "The document does not contain relevant information."
            };
        }

        var context = string.Join(
            "\n\n",
            chunks.Select(x => x.Content));

        var answer = await _answerGenerationService.GenerateAnswerAsync(
            question,
            context,
            cancellationToken);

        return new QuestionAnswerResponse
        {
            Answer = answer,
            Sources = chunks
            .GroupBy(x => x.PageNumber)
            .Select(group => new SourceReference
            {
                PageNumber = group.Key,
                Content = string.Join(
                    "\n\n",
                    group.Select(x => x.Content).Distinct())
            })
            .ToList()
        };
    }
}
