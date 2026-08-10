using TestForge.Core.Domain;

namespace BlazorApp.Services.Notifications;

public interface INotificationService
{
    Task SendRunCompletionAsync(RunResult run, TestGroup group, CancellationToken ct = default);
    Task SendTestNotificationAsync(NotificationConfig config, CancellationToken ct = default);
}
