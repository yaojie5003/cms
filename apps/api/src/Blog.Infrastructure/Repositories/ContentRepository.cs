using Blog.Application.Abstractions;

using Blog.Infrastructure.Persistence;

namespace Blog.Infrastructure.Repositories;

public class ContentRepository : IContentRepository
{
    private readonly BlogDbContext
        _dbContext;

    public ContentRepository(
        BlogDbContext dbContext
    )
    {
        _dbContext = dbContext;
    }

    public async Task<Content?> AddAsync(Content content, CancellationToken cancellationToken)
    {
        await _dbContext.AddAsync(content, cancellationToken);
        return content;
    }

    public async Task<Content?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Contents.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

}