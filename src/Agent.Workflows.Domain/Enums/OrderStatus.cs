namespace Agent.Workflows.Domain.Enums;

public enum OrderStatus
{
    Created,
    Validated,
    StockReserved,
    NotificationSent,
    Completed,
    Failed
}
