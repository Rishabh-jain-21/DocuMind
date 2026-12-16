using System;
using System.Collections.Generic;
using System.Text;

namespace DocuMind.Application.Interfaces
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default);
    }
}
