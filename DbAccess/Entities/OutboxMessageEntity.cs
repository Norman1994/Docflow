using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbAccess.Entities
{
    [Table("outbox_message", Schema = "document_service")]
    public class OutboxMessageEntity
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("type")]
        public string Type { get; set; } = string.Empty;

        [Column("payload")]
        public string Payload { get; set; } = string.Empty;

        [Column("publisher_id")]
        public string? PublisherId { get; set; }

        [Column("locked_version")]
        public long LockedVersion { get; set; }

        [Column("locked_at")]
        public DateTime? LockedAt { get; set; }

        [Column("locked_until")]
        public DateTime? LockedUntil { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("published_at")]
        public DateTime? PublishedAt { get; set; }

        [Column("retry_count")]
        public int RetryCount { get; set; }

        [Column("next_attempt_at")]
        public DateTime? NextAttemptAt { get; set; }
    }
}
