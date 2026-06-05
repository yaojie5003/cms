namespace Blog.Application.Contents.Commands.PublishContent;

public class PublishContentCommandHandler
{
    private readonly IContentRepository _repository;
    private readonly IUnitWork _unitWork;

    public PublishContentCommandHandler(
        IContentRepository repository,
        IUnitWork unitWork)
    {
        _repository = repository;
        _unitWork = unitWork;
    }

    public async Task Handle(PublishContentCommand command, CancellationToken cancellationToken)
    {
        var content = await _repository.GetAsync(command.ContentId, cancellationToken);

        if (content is null)
            return;

        content.Publish();

        await _unitWork.SaveChangesAsync(cancellationToken);
    }
}