using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OpenMES.StravaImport.Infrastructure.Data;

public sealed class StravaImportDbContextFactory : IDesignTimeDbContextFactory<StravaImportDbContext>
{
    public StravaImportDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<StravaImportDbContext>();

        // Used only by EF Core design-time commands. Runtime uses the Aspire
        // connection string supplied by the AppHost.
        optionsBuilder.UseSqlServer(
            "Server=localhost,14333;Database=StravaImportDB;User Id=sa;Password=Your_local_dev_password_here;TrustServerCertificate=True;",
            sqlOptions => sqlOptions.MigrationsAssembly(typeof(StravaImportDbContext).Assembly.FullName));

        return new StravaImportDbContext(optionsBuilder.Options);
    }
}
