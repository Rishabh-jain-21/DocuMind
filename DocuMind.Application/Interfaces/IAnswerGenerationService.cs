namespace DocuMind.Application.Interfaces;

public interface IAnswerGenerationService
{
    Task<string> GenerateAnswerAsync(string question, string context, CancellationToken cancellationToken = default);
}