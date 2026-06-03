using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WeatherWorkerService.Data;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=tcp:127.0.0.1,1433;Database=blog;User Id=sa;Password=Strong!Passw0rd123;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;",
            sqlServerOptions => sqlServerOptions.MigrationsHistoryTable("__WeatherWorkerServiceMigrations"));

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
