namespace Domain.Events;

using Domain.Interfaces;
public record VerificationCompletedWithError(Guid Id) : IDomainEvent
{
    public DateTime OccuredAt { get; } = DateTime.UtcNow;
}
