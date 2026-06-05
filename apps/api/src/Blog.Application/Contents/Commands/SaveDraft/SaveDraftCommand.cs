namespace Blog.Application.Contents.Commands.SaveDraft;

public sealed record SaveDraftCommand(
    Guid ContentId,

    string Markdown
);