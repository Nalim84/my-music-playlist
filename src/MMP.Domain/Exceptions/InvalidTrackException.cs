namespace MMP.Domain.Exceptions;

public sealed class InvalidTrackException(string message) : DomainException(message);
