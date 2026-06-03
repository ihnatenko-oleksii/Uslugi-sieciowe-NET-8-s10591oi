using Microsoft.EntityFrameworkCore;
using WeatherWorkerService.Models;

namespace WeatherWorkerService.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Weather> Weather => Set<Weather>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Weather>(entity =>
        {
            entity.Property(weather => weather.City).IsRequired().HasMaxLength(100);
            entity.Property(weather => weather.Country).HasMaxLength(10);
            entity.Property(weather => weather.Condition).HasMaxLength(100);
            entity.Property(weather => weather.Description).HasMaxLength(250);
        });
    }
}
