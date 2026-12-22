namespace Domain.Interfaces;

public interface IDomainEvent
{
    DateTime OccuredAt { get; }
}
