using Domain.Models;

namespace Domain.Errors;
public sealed class InvalidDocumentStateTransitionException : Exception
{
    public InvalidDocumentStateTransitionException(DocumentState from, DocumentState to)
    : base($"Недопустимый переход из {from} в {to}")
    {
    }
}
