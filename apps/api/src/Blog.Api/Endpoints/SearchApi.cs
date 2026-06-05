using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Endpoints;

public static class SearchApi
{
    public static RouteGroupBuilder AddSearchApi(this IEndpointRouteBuilder application)
    {
        var todosApi = application.MapGroup("api/search");
        todosApi.MapGet("Search", SearchAsync);
        todosApi.MapGet("semantic", SemanticSearchAsync);
        return todosApi;
    }

    private static async Task<IResult> SemanticSearchAsync([FromQuery]        string query, IEmbeddingService embedding, ISearchQueries queries, CancellationToken cancellationToken)
    {
         
        var result =
            await queries                .SemanticSearchAsync(
                    embedding,
                    cancellationToken
                );

        return TypedResults.Json(result);
    }

    private static async Task<IResult> SearchAsync([FromQuery] string keyword, ISearchQueries queries, CancellationToken cancellationToken)
    {
        var result = await queries.SearchAsync(keyword, cancellationToken);

        return TypedResults.Json(ResultDto.Success(result));
    }
}