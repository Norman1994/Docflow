namespace Domain.Models
{
    public enum DocumentState
    {
        Registered,
        InVerification,
        VerifiedSuccessfully,
        VerifiedWithErrors,
        ProcessError
    }
}