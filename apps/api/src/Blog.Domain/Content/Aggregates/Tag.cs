namespace Blog.Domain.Content.Aggregates;

public sealed class Tag
{
    public Guid Id
    {
        get;
        private set;
    }

    public string Name
    {
        get;
        private set;
    }

    public string Slug
    {
        get;
        private set;
    }
}