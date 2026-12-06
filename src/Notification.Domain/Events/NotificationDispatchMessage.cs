using Notification.Domain.Enums;

namespace Notification.Domain.Events;

public record NotificationDispatchMessage(
    Guid DeliveryId,
    Guid CampaignId,
    Guid UserId,
    NotificationChannel Channel,
    string RecipientAddress,
    string Subject,
    string Body,
    int RetryCount = 0
);