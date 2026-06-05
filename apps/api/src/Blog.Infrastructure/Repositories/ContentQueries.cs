namespace Blog.Infrastructure.Queries;

public class ContentQueries : IContentQueries
{
    private readonly string _connectionString;

    public ContentQueries(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<IReadOnlyList<ContentListItemResponse>> GetListAsync(CancellationToken cancellationToken)
    {
        const string sql = "SELECT id, title, slug, type, status, updated_at AS UpdatedAt FROM contents ORDER BY updated_at DESC";
        await using var connection = new NpgsqlConnection(_connectionString);
        var result = await connection.QueryAsync<ContentListItemResponse>(sql);
        return result.ToList();
    }

    public async Task<ContentDetailResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sql = "SELECT id, title, slug, description, markdown, tags, type, status, created_at AS CreatedAt, updated_at AS UpdatedAt FROM contents WHERE id = @Id";
        await using var connection = new NpgsqlConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<ContentDetailResponse>(sql, new { Id = id });
    }
}