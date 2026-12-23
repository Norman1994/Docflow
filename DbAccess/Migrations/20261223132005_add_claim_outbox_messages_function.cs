using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbAccess.Migrations
{
    public partial class add_claim_outbox_messages_function : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($@"CREATE OR REPLACE FUNCTION document_service.claim_outbox_messages(
    p_batch_size INT,
    p_publisher_id TEXT,
    p_lease_duration INT
)
RETURNS SETOF document_service.outbox_message
LANGUAGE plpgsql
AS $$
BEGIN
    -- Проверка параметров
    IF p_batch_size <= 0 THEN
        RAISE EXCEPTION 'Batch size must be greater than zero';
    END IF;

    IF p_publisher_id IS NULL OR TRIM(p_publisher_id) = '' THEN
        RAISE EXCEPTION 'Publisher ID cannot be empty';
    END IF;

    IF p_lease_duration <= 0 THEN
        RAISE EXCEPTION 'Lease duration must be greater than zero';
    END IF;

    -- Получение и резервирование сообщений
    RETURN QUERY
    WITH selected_messages AS
    (
        SELECT *
        FROM document_service.outbox_message
        WHERE published_at IS NULL
          AND (locked_until IS NULL OR locked_until <= NOW())
          AND (next_attempt_at IS NULL OR next_attempt_at <= NOW())
        ORDER BY created_at
        LIMIT p_batch_size
        FOR UPDATE SKIP LOCKED
    )

    UPDATE document_service.outbox_message AS messages
    SET
        publisher_id = p_publisher_id,
        locked_at = NOW(),
        locked_until = NOW() + (p_lease_duration * INTERVAL '1 second'),
        locked_version = messages.locked_version + 1
    FROM selected_messages
    WHERE messages.id = selected_messages.id
    RETURNING messages.*;

END;
$$;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($@"
            DROP FUNCTION IF EXISTS
            document_service.claim_outbox_messages(INT, TEXT, INT);
            ");
        }
    }
}
