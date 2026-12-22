namespace Domain.Models;

using Errors;
using Events;
using Interfaces;

public sealed class Document
{
    #region private fields

    private readonly List<IDomainEvent> _events = new();

    #endregion

    #region properties

    public Guid Id { get; set; }

    public string Author { get; set; } = string.Empty;

    public DocumentState State { get; private set; }

    public IReadOnlyCollection<IDomainEvent> Events => _events;

    #endregion

    #region constructors

    public Document(string author)
    {
        Author = author;
        State = DocumentState.Registered;

        _events.Add(new DocumentRegistered(Id));
    }

    public Document(Guid id, string author, DocumentState state)
    {
        Id = id;
        Author = author;
        State = state;
    }

    #endregion

    #region public methods

    public static Document Register(string author)
    {
        return new Document(author);
    }

    public void StartVerification()
   => ChangeState(DocumentState.InVerification);

    public void CompleteVerificationSuccessfully()
    {
        ChangeState(DocumentState.VerifiedSuccessfully);
        _events.Add(new VerificationSuccessfullyCompleted(Id));
    }

    public void CompleteVerificationWithErrors()
    {
        ChangeState(DocumentState.VerifiedWithErrors);
        _events.Add(new VerificationCompletedWithError(Id));
    }

    public void FailProcess()
        => ChangeState(DocumentState.ProcessError);

    public void RestartVerification()
        => ChangeState(DocumentState.InVerification);

    public void ClearEvents() => _events.Clear();

    #endregion

    #region private methods

    private void ChangeState(DocumentState newState)
    {
        if (!IsTransitionAllowed(State, newState))
        {
            throw new InvalidDocumentStateTransitionException(State, newState);
        }

        State = newState;
    }

    private static bool IsTransitionAllowed(DocumentState from, DocumentState to)
    {
        return from switch
        {
            DocumentState.Registered =>
                to == DocumentState.InVerification,

            DocumentState.InVerification =>
                to == DocumentState.VerifiedSuccessfully ||
                to == DocumentState.VerifiedWithErrors ||
                to == DocumentState.ProcessError,

            DocumentState.VerifiedWithErrors =>
                to == DocumentState.InVerification,

            _ => false
        };
    }

    #endregion
}
