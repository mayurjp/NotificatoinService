using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

public class NotificationMessage
{
    public string ExternalId { get; init; } = string.Empty;
    public string Channel { get; init; } = string.Empty;
    public string Recipient { get; init; } = string.Empty;
    public string? Subject { get; init; }
    public string Body { get; init; } = string.Empty;
}
