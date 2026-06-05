
namespace Blog.Application.Abstractions;
public interface IUnitWork : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}