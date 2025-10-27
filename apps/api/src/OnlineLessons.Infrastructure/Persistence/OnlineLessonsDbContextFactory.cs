using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using OnlineLessons.Infrastructure.Services;

namespace OnlineLessons.Infrastructure.Persistence;

public sealed class OnlineLessonsDbContextFactory : IDesignTimeDbContextFactory<OnlineLessonsDbContext>
{
    public OnlineLessonsDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection connection string is not configured.");

        var builder = new DbContextOptionsBuilder<OnlineLessonsDbContext>();
        builder.UseNpgsql(connectionString);

        return new OnlineLessonsDbContext(builder.Options, new SystemDateTimeProvider());
    }
}
