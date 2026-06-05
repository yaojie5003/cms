namespace Blog.Infrastructure.EntityConfigurations;

public class ContentEntityConfiguration : IEntityTypeConfiguration<Content>
{
    public void Configure(EntityTypeBuilder<Content> entityConfiguration)
    {
        var builder = entityConfiguration.ToTable("contents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Slug).HasMaxLength(200);
        builder.Property(x => x.Markdown).HasColumnType("text");
        builder.Property(x => x.Embedding).HasColumnType("vector(1536)");
    }
}