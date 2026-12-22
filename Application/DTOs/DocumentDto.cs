using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class DocumentDto
    {
        public Guid Id { get; set; }

        public string Author { get; set; } = string.Empty;

        public DocumentState State { get; set; }

        public static Document ToDocument(DocumentDto dto)
        {
            return new Document(dto.Id, dto.Author, dto.State);
        }
    }
}
