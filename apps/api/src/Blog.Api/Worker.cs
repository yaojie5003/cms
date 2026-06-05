namespace Blog.Api;

/// <summary>
/// 后台启动服务
/// </summary>
public class Worker : IHostedService
{
    private readonly IServiceProvider _provider;

    public Worker(IServiceProvider provider) => _provider = provider;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = _provider.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
        await context.Database.MigrateAsync();
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}