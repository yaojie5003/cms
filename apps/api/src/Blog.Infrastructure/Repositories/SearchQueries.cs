using Pgvector;

namespace Blog.Infrastructure.Repositories;

public class SearchQueries : ISearchQueries
{
    private readonly string _connectionString;

    public SearchQueries(
        IConfiguration configuration
    )
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<IReadOnlyList<SearchResultResponse>> SearchAsync(string keyword, CancellationToken cancellationToken)
    {
        const string sql = "SELECT id, title, slug, description, ts_rank(search_vector, plainto_tsquery(@Keyword)) AS rank FROM contents WHERE search_vector @@plainto_tsquery ( @Keyword ) ORDER BY rank DESC LIMIT 20 ";

        await using var connection = new NpgsqlConnection(_connectionString);
        var result = await connection.QueryAsync<SearchResultResponse>(sql, new { Keyword = keyword });
        return result.ToList();
    }

    public async Task<IReadOnlyList<SearchResultResponse>> SemanticSearchAsync(float[] embedding, CancellationToken cancellationToken)
    {
        const string sql =
        """
    SELECT id, title, slug, description, embedding
        <->
        @Embedding AS distance FROM contents ORDER BY distance LIMIT 10
    """;

        await using var connection = new NpgsqlConnection(_connectionString);
        var result = await connection.QueryAsync<SearchResultResponse>(sql, new { Embedding = new Vector(embedding) });
        return result.ToList();
    }
}
