using Blog.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddApplicationServices();

var app = builder.Build();

var apiBuilder = app.NewVersionedApi();
apiBuilder.AddContentsApi();

app.Run();