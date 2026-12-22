using Application.DTOs;
using Application.Interfaces;
using DbAccess.Implementation;
using Microsoft.EntityFrameworkCore;

namespace DbAccess.Repos
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly DocflowDbContext _docflowDbContext;

        public OutboxRepository(DocflowDbContext docflowDbContext)
        {  
            _docflowDbContext = docflowDbContext;
        }

        public async Task<IEnumerable<OutboxMessageDto>> ClaimOutboxMessages(int batchSize, string publisherId, int leaseDuration)
        {
            var messages = await _docflowDbContext.OutboxMessages
                .FromSqlInterpolated($@"
                    SELECT * FROM docflow.claim_outbox_messages(
                        {batchSize},
                        {publisherId},
                        {leaseDuration}
                        )
                ").ToListAsync();

            return messages.Select(x => new OutboxMessageDto(x.Id, x.Type, x.Payload, x.PublisherId, x.LockedVersion, x.LockedUntil, x.RetryCount));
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
