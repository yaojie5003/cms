namespace Blog.Application.Contents.Commands.CreateContent;

public sealed record CreateContentCommand(string Title, ContentType Type);