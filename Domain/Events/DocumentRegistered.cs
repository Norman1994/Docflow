namespace Domain.Events;

using Domain.Interfaces;

public sealed record DocumentRegistered(Guid Id) : IDomainEvent
{
    public DateTime OccuredAt { get; } = DateTime.UtcNow;
}
