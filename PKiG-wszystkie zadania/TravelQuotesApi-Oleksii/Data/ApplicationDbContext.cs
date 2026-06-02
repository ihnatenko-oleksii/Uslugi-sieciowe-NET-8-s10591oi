using Microsoft.EntityFrameworkCore;
using TravelQuotesApi_Oleksii.Models;

namespace TravelQuotesApi_Oleksii.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Quote> Quotes => Set<Quote>();
}
