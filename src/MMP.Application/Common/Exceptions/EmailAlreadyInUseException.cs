namespace MMP.Application.Common.Exceptions;

public sealed class EmailAlreadyInUseException(string email) : Exception($"E-mail '{email}' is already registered.");