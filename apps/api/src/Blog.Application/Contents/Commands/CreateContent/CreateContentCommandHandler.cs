namespace Blog.Application.Contents.Commands.CreateContent;

public class CreateContentCommandHandler
{
    private readonly IContentRepository _repository;
    private readonly IUnitWork _unitWork;

    public CreateContentCommandHandler(IContentRepository repository, IUnitWork unitWork)
    {
        _repository = repository;
        _unitWork = unitWork;
    }

    public async Task<Guid> Handle(CreateContentCommand command, CancellationToken cancellationToken)
    {
        var content = new Content(command.Title, command.Type);
        await _repository.AddAsync(content, cancellationToken);
        await _unitWork.SaveChangesAsync(cancellationToken);
        return content.Id;
    }
}