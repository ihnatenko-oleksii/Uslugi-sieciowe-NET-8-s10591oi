using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WeatherWorkerService;
using WeatherWorkerService.Data;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
var isDesignTime = builder.Environment.IsEnvironment("DesignTime");

if (isDesignTime)
{
    return;
}

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(
        connectionString,
        sqlServerOptions => sqlServerOptions.MigrationsHistoryTable("__WeatherWorkerServiceMigrations")),
    ServiceLifetime.Singleton,
    ServiceLifetime.Singleton);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await EnsureDatabaseAsync(host.Services, connectionString);
host.Run();

static async Task EnsureDatabaseAsync(IServiceProvider services, string connectionString)
{
    var sqlConnectionBuilder = new SqlConnectionStringBuilder(connectionString);
    var databaseName = sqlConnectionBuilder.InitialCatalog;

    if (string.IsNullOrWhiteSpace(databaseName))
    {
        throw new InvalidOperationException("The target database name is missing from the connection string.");
    }

    var masterConnectionBuilder = new SqlConnectionStringBuilder(connectionString)
    {
        InitialCatalog = "master"
    };

    await using (var connection = new SqlConnection(masterConnectionBuilder.ConnectionString))
    {
        await connection.OpenAsync();

        var escapedDatabaseName = databaseName.Replace("]", "]]");

        await using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF DB_ID(@databaseName) IS NULL
            BEGIN
                CREATE DATABASE [{escapedDatabaseName}]
            END
            """;
        command.Parameters.AddWithValue("@databaseName", databaseName);

        await command.ExecuteNonQueryAsync();
    }

    var dbContext = services.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}
