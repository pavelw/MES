using Microsoft.EntityFrameworkCore;
using OpenMES.StravaImport.Core.Models;

namespace OpenMES.StravaImport.Infrastructure.Data;

public sealed class StravaImportDbContext(DbContextOptions<StravaImportDbContext> options)
    : DbContext(options)
{
    public DbSet<StravaEmailMessage> EmailMessages => Set<StravaEmailMessage>();

    public DbSet<StravaActivity> Activities => Set<StravaActivity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StravaEmailMessage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.MessageId).IsUnique();
            entity.Property(x => x.MessageId).HasMaxLength(500).IsRequired();
            entity.Property(x => x.SenderEmail).HasMaxLength(320).IsRequired();
            entity.Property(x => x.Subject).HasMaxLength(500);
            entity.Property(x => x.ActivityUrl).HasMaxLength(2048);
            entity.Property(x => x.ProcessingStatus).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<StravaActivity>(entity =>
        {
            entity.HasKey(x => x.ActivityId);
            entity.Property(x => x.Name).HasMaxLength(300);
            entity.Property(x => x.ActivityUrl).HasMaxLength(2048);
        });
    }
}
