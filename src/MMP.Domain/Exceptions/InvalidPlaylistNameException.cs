namespace MMP.Domain.Exceptions;

public sealed class InvalidPlaylistNameException(string message) : DomainException(message);
