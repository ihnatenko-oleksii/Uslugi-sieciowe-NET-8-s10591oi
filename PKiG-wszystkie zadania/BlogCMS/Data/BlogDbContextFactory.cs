using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BlogCMS.Data;

public class BlogDbContextFactory : IDesignTimeDbContextFactory<BlogDbContext>
{
    public BlogDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BlogDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=tcp:127.0.0.1,1433;Database=blog;User Id=sa;Password=Strong!Passw0rd123;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;",
            sqlServerOptions => sqlServerOptions.EnableRetryOnFailure());

        return new BlogDbContext(optionsBuilder.Options);
    }
}
