using Application.DTOs;

namespace Application.Interfaces
{
    public interface IOutboxRepository
    {
        Task<IEnumerable<OutboxMessageDto>> ClaimOutboxMessages(int batchSize, string publisherId, int leaseDuration);

        Task MarkAsPublished(IEnumerable<OutboxMessageDto> sendesMessages, int lockedVersion);

        Task ScheduleRetry(IEnumerable<OutboxMessageDto> notSenderMessages, int lockedVersion);
    }
}
