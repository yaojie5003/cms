namespace Blog.Infrastructure.Persistence;

public class BlogDbContext : DbContext, IUnitWork
{
    public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options)
    {

    }

    public DbSet<Content> Contents => Set<Content>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("blog");
        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.ApplyConfiguration(new ContentEntityConfiguration());

    }
}