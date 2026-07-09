using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Abstractions;
using NotificationService.Application.Services;
using NotificationService.Domain.Abstractions;
using NotificationService.Infrastructure.Dispatchers;
using NotificationService.Infrastructure.Messaging;
using NotificationService.Infrastructure.Options;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Repositories;
using NotificationService.Infrastructure.Services;

namespace NotificationService.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("NotificationDb"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(3);
                    sqlOptions.CommandTimeout(30);
                }));

        services.Configure<RabbitMqOptions>(cfg =>
            configuration.GetSection(RabbitMqOptions.SectionName).Bind(cfg));

        services.Configure<ChannelOptions>(cfg =>
            configuration.GetSection(ChannelOptions.SectionName).Bind(cfg));

        services.Configure<RetryPolicyOptions>(cfg =>
            configuration.GetSection(RetryPolicyOptions.SectionName).Bind(cfg));

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<RabbitMqConsumer>();
        services.AddScoped<IRabbitMqPublisher>(sp => sp.GetRequiredService<RabbitMqConsumer>());
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IDeadLetterRepository, DeadLetterRepository>();

        services.AddScoped<IRetryPolicyService, RetryPolicyService>();
        services.AddScoped<IDeadLetterService, Application.Services.DeadLetterService>();
        services.AddScoped<NotificationOrchestrator>();

        services.AddScoped<IChannelDispatcher, EmailDispatcher>();
        services.AddScoped<IChannelDispatcher, SmsDispatcher>();
        services.AddScoped<IChannelDispatcher, PushNotificationDispatcher>();

        return services;
    }
}
