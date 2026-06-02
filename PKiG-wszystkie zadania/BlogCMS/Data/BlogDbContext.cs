using Microsoft.EntityFrameworkCore;
using BlogCMS.Models;

namespace BlogCMS.Data;

public class BlogDbContext(DbContextOptions<BlogDbContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Post>(entity =>
        {
            entity.Property(post => post.Title).IsRequired().HasMaxLength(200);
            entity.Property(post => post.Content).IsRequired();
            entity.Property(post => post.ImageUrl).HasMaxLength(500);
        });
    }
}
