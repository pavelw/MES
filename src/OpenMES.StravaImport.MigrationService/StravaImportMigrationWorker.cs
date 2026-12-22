using Microsoft.EntityFrameworkCore;
using OpenMES.StravaImport.Infrastructure.Data;

namespace OpenMES.StravaImport.MigrationService;

public sealed class StravaImportMigrationWorker(
    IServiceScopeFactory scopeFactory,
    IHostApplicationLifetime applicationLifetime,
    ILogger<StravaImportMigrationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<StravaImportDbContext>();

            logger.LogInformation("Applying Strava Import database migrations.");
            await dbContext.Database.MigrateAsync(stoppingToken);
            logger.LogInformation("Strava Import database migrations completed.");
        }
        catch (Exception exception)
        {
            logger.LogCritical(exception, "Strava Import database migration failed.");
            throw;
        }
        finally
        {
            applicationLifetime.StopApplication();
        }
    }
}
