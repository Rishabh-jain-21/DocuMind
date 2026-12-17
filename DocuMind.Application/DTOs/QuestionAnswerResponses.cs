using DocuMind.Application.DTOs;

namespace DocuMind.Application.DTOs;

public class QuestionAnswerResponse
{
    public string Answer { get; set; } = string.Empty;

    public List<SourceReference> Sources { get; set; } = new();
}