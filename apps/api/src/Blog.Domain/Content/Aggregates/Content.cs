namespace Blog.Domain.Content.Aggregates;

public class Content
{
    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Slug { get; private set; }

    public string Description { get; private set; }

    public string Markdown { get; private set; }

    public ContentType Type { get; private set; }

    public ContentStatus Status { get; private set; }
    public string SeoTitle { get; private set; }

    public string SeoDescription { get; private set; }

    public long CreatedAt { get; private set; }

    public long UpdatedAt { get; private set; }
    public Vector? Embedding { get; private set; }

    private readonly List<string> _tags = [];

    //public IReadOnlyCollection<string> Tags => _tags;
    public ICollection<ContentTag>
        Tags
    {
        get;
        private set;
    }

    public ICollection<ContentLink>
        OutgoingLinks
    {
        get;
        private set;
    }

    public ICollection<ContentLink>
        IncomingLinks
    {
        get;
        private set;
    }

    /*
    ========================
    Search
    ========================
    */

    public string? SearchVector
    {
        get;
        private set;
    }

    protected Content()
    {

    }

    public Content(string title, ContentType type)
    {
        Id = Guid.NewGuid();

        Title = title;

        Type = type;

        Slug = GenerateSlug(title);

        Description = string.Empty;

        Markdown = string.Empty;

        Status = ContentStatus.Draft;

        CreatedAt = DateTime.Now.ToUTCMillisecond();

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }

    public void UpdateMarkdown(string markdown)
    {
        Markdown = markdown;

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }

    public void UpdateMeta(string title, string slug, string description)
    {
        Title = title;

        Slug = slug;

        Description = description;

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }

    public void Publish()
    {
        Status = ContentStatus.Published;

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }

    private string GenerateSlug(string title)
    {
        return title.ToLower().Replace(' ', '-');
    }

    public void SubmitReview()
    {
        Status = ContentStatus.Review;

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }

    public void Archive()
    {
        Status = ContentStatus.Archived;

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }

    public void Unpublish()
    {
        Status = ContentStatus.Draft;

        UpdatedAt = DateTime.Now.ToUTCMillisecond();
    }
}