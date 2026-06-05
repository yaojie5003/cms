namespace Blog.Application.Contents.Queries.Models;

public sealed class ContentDetailResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; }
    public string Html { get; set; }

    public string Slug { get; set; }

    public string Description { get; set; }

    public string Markdown { get; set; }

    public string[] Tags { get; set; }

    public int Type { get; set; }

    public int Status { get; set; }

    public long CreatedAt { get; set; }

    public long UpdatedAt { get; set; }
}