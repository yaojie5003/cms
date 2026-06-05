using Blog.Application.Contents.Commands.CreateContent;
using Blog.Application.Contents.Commands.PublishContent;
using Blog.Application.Contents.Services;
using Blog.Domain.Content.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Microsoft.AspNetCore.Routing;

public static class ContentsApi
{
    public static RouteGroupBuilder AddContentsApi(this IEndpointRouteBuilder application)
    {
        var todosApi = application.MapGroup("api/contents");
        todosApi.MapPost("{id:guid}/draft", SaveDraft);
        todosApi.MapGet("list", GetList);
        todosApi.MapGet("{id:guid}", GetContent);
        todosApi.MapPost("create", Create);
        todosApi.MapPost("{id:guid}/publish", Publish);
        return todosApi;
    }

    private static async Task<IResult> Publish([FromRoute] Guid id, PublishContentCommandHandler handler, CancellationToken cancellationToken)
    {
        await handler.Handle(new PublishContentCommand(id), cancellationToken);

        return TypedResults.Ok(ResultDto.Success());
    }

    private static async Task<IResult> Create([FromBody] CreateContentRequest request, CreateContentCommandHandler handler, CancellationToken cancellationToken)
    {
        var id = await handler.Handle(new CreateContentCommand(request.Title, request.Type), cancellationToken);

        return TypedResults.Ok(ResultDto.Success(id.ToString()));
    }

    private static async Task<IResult> SaveDraft([FromQuery] Guid id, [FromBody] SaveDraftRequest request, SaveDraftCommandHandler handler, CancellationToken cancellationToken)
    {
        var command = new SaveDraftCommand(id, request.Markdown);
        await handler.Handle(command, cancellationToken);
        return TypedResults.Ok(ResultDto.Success());
    }
    private static async Task<IResult> GetList(IContentQueries queries, CancellationToken cancellationToken)
    {
        var result = await queries.GetListAsync(cancellationToken);
        return TypedResults.Ok(ResultDto.Success(result));
    }

    private static async Task<IResult> GetContent([FromRoute]Guid id, IContentQueries queries, MarkdownRenderer render, CancellationToken cancellationToken)
    {
        var result = await queries.GetAsync(id, cancellationToken);

        if (result is null)
        {
            return TypedResults.NotFound();
        }
        result.Html = render.Render(result.Markdown);
        return TypedResults.Ok(ResultDto.Success(result));
    }
}
public sealed record SaveDraftRequest(string Markdown);
public sealed record CreateContentRequest(string Title, ContentType Type);