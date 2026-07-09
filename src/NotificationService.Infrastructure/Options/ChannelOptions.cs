namespace NotificationService.Infrastructure.Options;

public class ChannelOptions
{
    public const string SectionName = "Channels";

    public ChannelConfig Email { get; set; } = new();
    public ChannelConfig Sms { get; set; } = new();
    public ChannelConfig Push { get; set; } = new();
}

public class ChannelConfig
{
    public bool Enabled { get; set; } = true;
    public double SimulatedFailureRate { get; set; } = 0.2;
    public int SimulatedDelayMs { get; set; } = 200;
}
