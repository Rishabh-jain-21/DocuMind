using System.Text.Json.Serialization;
using DocuMind.Infrastructure.Persistence;
using DocuMind.Infrastructure.Pdf;
using Microsoft.EntityFrameworkCore;
using DocuMind.Application.Interfaces;
using DocuMind.Infrastructure.Repositories;
using DocuMind.Application.Services;
using DocuMind.Infrastructure.AI;
using DocuMind.API.Middleware;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(
        0, AppJsonSerializerContext.Default);
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IPdfTextExtractor, PdfTextExtractor>();
builder.Services.AddScoped<DocumentIngestionService>();
builder.Services.AddScoped<TextChunker>();
builder.Services.AddHttpClient<IEmbeddingService, GeminiEmbeddingService>();
builder.Services.AddHttpClient<IAnswerGenerationService, GeminiAnswerGenerationService>();
builder.Services.AddScoped<SemanticSearchService>();
builder.Services.AddScoped<PdfTextExtractor>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<DocumentQueryService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.UseVector()));
builder.Services.AddScoped<EmbeddingProcessingService>();
builder.Services.AddScoped<QuestionAnsweringService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Application = "DocuMind API",
        Timestamp = DateTime.UtcNow
    });
});

app.MapControllers();

app.Run();

[JsonSerializable(typeof(object))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}
