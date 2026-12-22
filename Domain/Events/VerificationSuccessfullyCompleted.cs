namespace Domain.Events;

using Domain.Interfaces;

public record VerificationSuccessfullyCompleted(Guid Id) : IDomainEvent
{
    public DateTime OccuredAt { get; } = DateTime.UtcNow;
}
