namespace Blog.Domain.Content.Aggregates;

public sealed class ContentLink
{
    public Guid SourceId
    {
        get;
        private set;
    }

    public Content Source
    {
        get;
        private set;
    }

    public Guid TargetId
    {
        get;
        private set;
    }

    public Content Target
    {
        get;
        private set;
    }
}