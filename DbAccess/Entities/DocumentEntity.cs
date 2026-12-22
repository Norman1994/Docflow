using Domain.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DbAccess.Entities
{
    [Table("document", Schema="document_service")]
    public class DocumentEntity
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("author")]
        public string Author { get; set; } = string.Empty;

        [Column("state")]
        public DocumentState State { get; set; }
    }
}
