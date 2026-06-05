using Blog.Application.Contents.Commands.CreateContent;
using Blog.Application.Contents.Commands.PublishContent;
using Blog.Application.Contents.Services;
using Blog.Application.Services;
using OpenAI;

namespace Blog.Api.Extensions;

public static class IHostApplicationExtension
{
    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
        var config = builder.Configuration;
        var env = builder.Environment;

        builder.Services.AddDbContext<BlogDbContext>(options =>
        {
            options.UseNpgsql(
                builder.Configuration.GetConnectionString("Default")
            );
        });
        builder.Services.AddScoped<IContentRepository, ContentRepository>();
        builder.Services.AddScoped<IContentQueries, ContentQueries>();
        builder.Services.AddScoped<ISearchQueries, SearchQueries>();
        builder.Services.AddScoped<IEmbeddingService, FakeEmbeddingService>();
      

       builder.Services.AddScoped<SaveDraftCommandHandler>();
        builder.Services.AddScoped<PublishContentCommandHandler>();
        builder.Services.AddScoped<CreateContentCommandHandler>();
        builder.Services.AddSingleton<MarkdownRenderer>();
        builder.Services.AddScoped<IUnitWork>(sp => sp.GetRequiredService<BlogDbContext>());
        builder.Services.AddHostedService<Worker>();
        builder.Services.AddApiVersioning(options =>
        {
            options.ReportApiVersions = true;
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = Asp.Versioning.ApiVersion.Default;
        });
    }
}