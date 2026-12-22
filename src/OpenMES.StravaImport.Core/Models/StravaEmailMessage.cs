namespace OpenMES.StravaImport.Core.Models;

public sealed class StravaEmailMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string MessageId { get; set; } = string.Empty;

    public string SenderEmail { get; set; } = string.Empty;

    public string? Subject { get; set; }

    public DateTimeOffset ReceivedAtUtc { get; set; }

    public string? ActivityUrl { get; set; }

    public string ProcessingStatus { get; set; } = "Pending";
}
