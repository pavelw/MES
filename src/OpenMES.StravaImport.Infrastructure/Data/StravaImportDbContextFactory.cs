using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OpenMES.StravaImport.Infrastructure.Data;

public sealed class StravaImportDbContextFactory : IDesignTimeDbContextFactory<StravaImportDbContext>
{
    public StravaImportDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("STRAVA_IMPORT_DB_CONNECTION")
            ?? throw new InvalidOperationException(
                "Set STRAVA_IMPORT_DB_CONNECTION before running EF Core migration commands.");

        var optionsBuilder = new DbContextOptionsBuilder<StravaImportDbContext>();
        optionsBuilder.UseSqlServer(
            connectionString,
            sqlOptions => sqlOptions.MigrationsAssembly(typeof(StravaImportDbContext).Assembly.FullName));

        return new StravaImportDbContext(optionsBuilder.Options);
    }
}
