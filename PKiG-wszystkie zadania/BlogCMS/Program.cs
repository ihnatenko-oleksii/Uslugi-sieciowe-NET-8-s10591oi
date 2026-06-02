using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BlogCMS.Data;
using BlogCMS.Interfaces;
using BlogCMS.Models;
using BlogCMS.Repositories;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<BlogDbContext>(options =>
    options.UseSqlServer(connectionString, sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));
builder.Services.AddScoped<IRepository<Post>, EfCoreRepository<Post>>();

var app = builder.Build();

await EnsureDatabaseAsync(app.Services, connectionString);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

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

    using var scope = services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
    await dbContext.Database.MigrateAsync();
}
