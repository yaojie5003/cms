namespace Blog.Domain.Content.Aggregates;

public sealed class ContentTag
{
    public Guid ContentId
    {
        get;
        private set;
    }

    public Guid TagId
    {
        get;
        private set;
    }

    public Content Content
    {
        get;
        private set;
    }

    public Tag Tag
    {
        get;
        private set;
    }
}