namespace Blog.Application.Services;

public interface IEmbeddingService
{
    Task<float[]> GenerateAsync(string content, CancellationToken cancellationToken);
}