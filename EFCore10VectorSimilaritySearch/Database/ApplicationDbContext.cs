using EFCore10VectorSimilaritySearch.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore10VectorSimilaritySearch.Database;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.Property(e => e.Embedding)
                  .HasColumnType("VECTOR(1024)");
        });
    }
}