namespace Blog.Application.Contents.Queries.Models;

public sealed class ContentListItemResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Slug { get; set; }

    public int Type { get; set; }

    public int Status { get; set; }

    public long UpdatedAt { get; set; }
}