using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Endpoints
{
    public static class PostsApi
    {
        public static RouteGroupBuilder AddPostsApi(this IEndpointRouteBuilder application)
        {
            var todosApi = application.MapGroup("api/public/posts");
            todosApi.MapGet("{slug}", GetAsync);
            return todosApi;
        }

        private static async Task<IResult> GetAsync([FromRoute]string slug, IContentQueries _queries, HttpContext context, CancellationToken cancellationToken)
        {
            var posts = await _queries.GetListAsync(cancellationToken);
            var post = posts.FirstOrDefault(x => x.Slug == slug);
            if (post is null)
            {
                return TypedResults.NotFound();
            }
            var detail = await _queries.GetAsync(post.Id, cancellationToken);
            return TypedResults.Json(ResultDto.Success(detail));
        }
    }
}
