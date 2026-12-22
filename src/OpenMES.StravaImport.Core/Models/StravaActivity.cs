namespace OpenMES.StravaImport.Core.Models;

public sealed class StravaActivity
{
    public long ActivityId { get; set; }

    public string? Name { get; set; }

    public string? ActivityUrl { get; set; }

    public double? DistanceMeters { get; set; }

    public int? MovingTimeSeconds { get; set; }

    public DateTimeOffset? StartDateUtc { get; set; }

    public DateTimeOffset ImportedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
