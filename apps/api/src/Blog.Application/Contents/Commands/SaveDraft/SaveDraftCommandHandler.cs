namespace Blog.Application.Contents.Commands.SaveDraft;

public class SaveDraftCommandHandler
{
    private readonly IContentRepository _repository;
    private readonly IUnitWork _unitWork;

    public SaveDraftCommandHandler(
        IContentRepository repository,
        IUnitWork unitWork
    )
    {
        _repository = repository;
        _unitWork = unitWork;
    }

    public async Task Handle(SaveDraftCommand command, CancellationToken cancellationToken)
    {
        var content = await _repository.GetAsync(command.ContentId, cancellationToken);

        if (content is null)
        {
            return;
        }

        content.UpdateMarkdown(command.Markdown);

        await _unitWork.SaveChangesAsync(cancellationToken);
    }
}