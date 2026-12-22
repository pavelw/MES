using Microsoft.EntityFrameworkCore;
using OpenMES.StravaImport.Infrastructure.Data;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddSqlServerDbContext<StravaImportDbContext>("strava-import-db");
builder.Services.AddHostedService<StravaImportMigrationWorker>();

var host = builder.Build();
host.Run();
