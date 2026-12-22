namespace Application;

using Application.DTOs;
using Application.Interfaces.Repos;
using Domain.Models;
using Interfaces;
using System.Threading;

public sealed class DocumentCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDocumentRepository _repository;

    public DocumentCommandHandler(IUnitOfWork unitOfWork, IDocumentRepository repository)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
    }

    public async Task Handle(RegisterDocumentCommand command, CancellationToken cancellationToken)
    {
        var document = Document.Register(command.Author);
        var documentDto = new DocumentDto { Id = document.Id, Author = document.Author, State = document.State };
        await _repository.AddAsync(documentDto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Handle(CompleteVerificationSuccessfullyCommand command, CancellationToken cancellationToken)
    {
        var documentDto = await _repository.GetByIdAsync(command.DocumentId);
        DocumentDto.ToDocument(documentDto).CompleteVerificationSuccessfully();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task Handle(CompleteVerificationWithErrorsCommand command, CancellationToken cancellationToken)
    {
        var documentDto = await _repository.GetByIdAsync(command.DocumentId);
        DocumentDto.ToDocument(documentDto).CompleteVerificationWithErrors();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

