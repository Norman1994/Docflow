namespace Application.Interfaces;

using Application.DTOs;
using Domain.Models;

public interface IDocumentRepository
{
    Task<DocumentDto> GetByIdAsync(Guid id, CancellationToken cancellation = default);

    Task AddAsync(DocumentDto document, CancellationToken cancellation = default);
}
