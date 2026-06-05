namespace Blog.Application.Search;

public sealed class SearchResultResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Slug { get; set; }

    public string Description { get; set; }

    public float Rank { get; set; }
}