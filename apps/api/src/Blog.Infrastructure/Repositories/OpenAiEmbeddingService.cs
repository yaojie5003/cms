using Blog.Application.Services;
using OpenAI;

namespace Blog.Infrastructure.Repositories;

public class OpenAiEmbeddingService : IEmbeddingService
{
    private readonly OpenAIClient _client;

    public OpenAiEmbeddingService(OpenAIClient client)
    {
        _client = client;
    }

    public async Task<float[]> GenerateAsync(string content, CancellationToken cancellationToken)
    {
       var response= await _client.GetEmbeddingClient("text-embedding-3-small").GenerateEmbeddingAsync(content,cancellationToken: cancellationToken);
        return response.Value.ToFloats().ToArray();
 
    }
}