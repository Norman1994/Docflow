using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record OutboxMessageDto(
        Guid Id,
        string Type,
        string Payload,
        string? PublisherId,
        long LockedVersion,
        DateTime? LockedUntil,
        int RetryCount);
}