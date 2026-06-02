using Microsoft.EntityFrameworkCore;
using BlogCMS.Models;

namespace BlogCMS.Data;

public class BlogDbContext(DbContextOptions<BlogDbContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Post>(entity =>
        {
            entity.Property(post => post.Title).IsRequired().HasMaxLength(200);
            entity.Property(post => post.Content).IsRequired();
            entity.Property(post => post.ImageUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(user => user.Username).IsRequired().HasMaxLength(100);
            entity.Property(user => user.Password).IsRequired().HasMaxLength(200);
            entity.Property(user => user.Role).IsRequired().HasMaxLength(50);
            entity.HasIndex(user => user.Username).IsUnique();
            entity.HasData(new AppUser
            {
                Id = 1,
                Username = "Grzegorz",
                Password = "TajneHaslo_1234",
                Role = "Admin"
            });
        });
    }
}
