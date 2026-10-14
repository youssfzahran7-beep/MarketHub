using MediatR;
using System;

namespace MarketHub.Domain.Events
{
    public record OrderPlacedEvent(
        Guid OrderId,
        Guid CustomerId,
        decimal TotalAmount
    ) : INotification;
}
