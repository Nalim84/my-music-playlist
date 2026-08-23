namespace MMP.Domain.Exceptions;

public sealed class InvalidUserException(string message) : DomainException(message);
