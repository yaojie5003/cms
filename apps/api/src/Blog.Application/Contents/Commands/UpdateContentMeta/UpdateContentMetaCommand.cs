namespace Blog.Application.Contents.Commands.UpdateContentMeta;

public sealed record UpdateContentMetaCommand(Guid ContentId, string Title, string Slug, string Description);