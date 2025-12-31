using Microsoft.EntityFrameworkCore;
using RedditSemanticSearch.Common.Models;

namespace RedditSemanticSearch.Common.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options)
    {
    }

    public DbSet<RedditPost> RedditPosts => Set<RedditPost>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RedditPost>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.RedditId).IsUnique();
            entity.HasIndex(e => e.IsProcessed);
            entity.HasIndex(e => new { e.Subreddit, e.CreatedUtc });
            
            entity.Property(e => e.Title).HasMaxLength(500);
            entity.Property(e => e.Author).HasMaxLength(100);
            entity.Property(e => e.Subreddit).HasMaxLength(100);
            entity.Property(e => e.RedditId).HasMaxLength(50);
        });
    }
}
