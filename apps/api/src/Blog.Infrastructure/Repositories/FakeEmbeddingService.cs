using Blog.Application.Services;

namespace Blog.Infrastructure.Repositories;

public sealed class FakeEmbeddingService : IEmbeddingService
{
    public Task<float[]> GenerateAsync(string content, CancellationToken cancellationToken)
    {
        /*
        临时返回空向量
        */

        return Task.FromResult(new float[1536]);
    }
}