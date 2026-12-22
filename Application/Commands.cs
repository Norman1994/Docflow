using Application.Interfaces;

namespace Application;

public record RegisterDocumentCommand(Guid CommandId, string Author) : ICommand;

public record StartVerificationCommand(Guid CommandId, Guid DocumentId) : ICommand;

public record CompleteVerificationSuccessfullyCommand(Guid CommandId, Guid DocumentId) : ICommand;

public record CompleteVerificationWithErrorsCommand(Guid CommandId, Guid DocumentId) : ICommand;
