namespace Blog.Application.Contents.Commands.UpdateContentMeta;

public class UpdateContentMetaCommandHandler
{
    private readonly IContentRepository _repository;
    private readonly IUnitWork _unitWork;

    public UpdateContentMetaCommandHandler(
        IContentRepository repository,
        IUnitWork unitWork
    )
    {
        _repository = repository;
        _unitWork = unitWork;
    }

    public async Task Handle(UpdateContentMetaCommand command, CancellationToken cancellationToken)
    {
        var content = await _repository.GetAsync(command.ContentId, cancellationToken);
        if (content is null) return;
        content.UpdateMeta(command.Title, command.Slug, command.Description);
        await _unitWork.SaveChangesAsync(cancellationToken);
    }
}