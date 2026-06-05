using Blog.Application.Contents.Queries.Models;

namespace Blog.Application.Abstractions;

public interface IContentQueries
{
    Task<IReadOnlyList<ContentListItemResponse>> GetListAsync(CancellationToken cancellationToken);

    Task<ContentDetailResponse?> GetAsync(Guid id, CancellationToken cancellationToken);
}