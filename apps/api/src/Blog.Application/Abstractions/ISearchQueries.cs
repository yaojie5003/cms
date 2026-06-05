using Blog.Application.Search;

namespace Blog.Application.Abstractions;

public interface ISearchQueries
{
    Task<IReadOnlyList<SearchResultResponse>> SearchAsync(string keyword, CancellationToken cancellationToken);
    Task<IReadOnlyList<SearchResultResponse>> SemanticSearchAsync(float[] embedding, CancellationToken cancellationToken);
}