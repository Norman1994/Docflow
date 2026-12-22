using Application.DTOs;
using Application.Interfaces;
using DbAccess.Implementation;

namespace DbAccess.Repos
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly DocflowDbContext _docflowDbContext;

        public OutboxRepository(DocflowDbContext docflowDbContext)
        {
            _docflowDbContext = docflowDbContext;
        }

        public Task<IEnumerable<OutboxMessageDto>> ClaimOutboxMessages(int batchSize, string publisherId, int leaseDuration)
        {
            throw new NotImplementedException();
        }

        public Task MarkAsPublished(IEnumerable<OutboxMessageDto> sendesMessages, int lockedVersion)
        {
            throw new NotImplementedException();
        }

        public Task ScheduleRetry(IEnumerable<OutboxMessageDto> notSenderMessages, int lockedVersion)
        {
            throw new NotImplementedException();
        }
    }
}
