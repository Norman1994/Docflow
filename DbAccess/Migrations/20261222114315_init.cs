using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbAccess.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_OutboxMessages",
                table: "OutboxMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Documents",
                table: "Documents");

            migrationBuilder.EnsureSchema(
                name: "document_service");

            migrationBuilder.RenameTable(
                name: "OutboxMessages",
                newName: "outbox_message",
                newSchema: "document_service");

            migrationBuilder.RenameTable(
                name: "Documents",
                newName: "document",
                newSchema: "document_service");

            migrationBuilder.RenameColumn(
                name: "Type",
                schema: "document_service",
                table: "outbox_message",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "Payload",
                schema: "document_service",
                table: "outbox_message",
                newName: "payload");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "document_service",
                table: "outbox_message",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RetryCount",
                schema: "document_service",
                table: "outbox_message",
                newName: "retry_count");

            migrationBuilder.RenameColumn(
                name: "PublisherId",
                schema: "document_service",
                table: "outbox_message",
                newName: "publisher_id");

            migrationBuilder.RenameColumn(
                name: "PublishedAt",
                schema: "document_service",
                table: "outbox_message",
                newName: "published_at");

            migrationBuilder.RenameColumn(
                name: "NextAttemptAt",
                schema: "document_service",
                table: "outbox_message",
                newName: "next_attempt_at");

            migrationBuilder.RenameColumn(
                name: "LockedVersion",
                schema: "document_service",
                table: "outbox_message",
                newName: "locked_version");

            migrationBuilder.RenameColumn(
                name: "LockedUntil",
                schema: "document_service",
                table: "outbox_message",
                newName: "locked_until");

            migrationBuilder.RenameColumn(
                name: "LockedAt",
                schema: "document_service",
                table: "outbox_message",
                newName: "locked_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "document_service",
                table: "outbox_message",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "State",
                schema: "document_service",
                table: "document",
                newName: "state");

            migrationBuilder.RenameColumn(
                name: "Author",
                schema: "document_service",
                table: "document",
                newName: "author");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "document_service",
                table: "document",
                newName: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_outbox_message",
                schema: "document_service",
                table: "outbox_message",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_document",
                schema: "document_service",
                table: "document",
                column: "id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_outbox_message",
                schema: "document_service",
                table: "outbox_message");

            migrationBuilder.DropPrimaryKey(
                name: "PK_document",
                schema: "document_service",
                table: "document");

            migrationBuilder.RenameTable(
                name: "outbox_message",
                schema: "document_service",
                newName: "OutboxMessages");

            migrationBuilder.RenameTable(
                name: "document",
                schema: "document_service",
                newName: "Documents");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "OutboxMessages",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "payload",
                table: "OutboxMessages",
                newName: "Payload");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OutboxMessages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "retry_count",
                table: "OutboxMessages",
                newName: "RetryCount");

            migrationBuilder.RenameColumn(
                name: "publisher_id",
                table: "OutboxMessages",
                newName: "PublisherId");

            migrationBuilder.RenameColumn(
                name: "published_at",
                table: "OutboxMessages",
                newName: "PublishedAt");

            migrationBuilder.RenameColumn(
                name: "next_attempt_at",
                table: "OutboxMessages",
                newName: "NextAttemptAt");

            migrationBuilder.RenameColumn(
                name: "locked_version",
                table: "OutboxMessages",
                newName: "LockedVersion");

            migrationBuilder.RenameColumn(
                name: "locked_until",
                table: "OutboxMessages",
                newName: "LockedUntil");

            migrationBuilder.RenameColumn(
                name: "locked_at",
                table: "OutboxMessages",
                newName: "LockedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "OutboxMessages",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "state",
                table: "Documents",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "author",
                table: "Documents",
                newName: "Author");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Documents",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OutboxMessages",
                table: "OutboxMessages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Documents",
                table: "Documents",
                column: "Id");
        }
    }
}
