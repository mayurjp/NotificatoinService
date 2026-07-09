using NotificationService.Domain.Abstractions;

namespace NotificationService.Infrastructure.Services;

public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
