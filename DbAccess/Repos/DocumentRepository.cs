namespace DbAccess.Repos;

using Domain.Errors;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using DbAccess.Implementation;
using DbAccess.Entities;
using Application.DTOs;

public sealed class DocumentRepository : IDocumentRepository
{
    private readonly DocflowDbContext _dbContext;
    public DocumentRepository(DocflowDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task AddAsync(DocumentDto document, CancellationToken cancellation = default)
    {
        await _dbContext.AddAsync(document, cancellation);
    }

    public async Task<DocumentDto> GetByIdAsync(Guid id, CancellationToken cancellation = default)
    {
        var documentEntity = await _dbContext.Documents.FirstOrDefaultAsync(x => x.Id == id) ?? 
            throw new ObjectNotFoundException(nameof(DocumentEntity), id);

        return new DocumentDto 
        { 
            Id = documentEntity.Id, 
            Author = documentEntity.Author, 
            State = documentEntity.State 
        };
    }
}
