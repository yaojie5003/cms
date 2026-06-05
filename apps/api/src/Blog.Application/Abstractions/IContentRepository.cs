namespace Blog.Application.Abstractions;

public interface IContentRepository
{
    Task<Content?> AddAsync(Content content, CancellationToken cancellationToken);
    Task<Content?> GetAsync(Guid id, CancellationToken cancellationToken);     
}