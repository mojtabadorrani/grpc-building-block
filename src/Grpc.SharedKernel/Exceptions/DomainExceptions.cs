namespace Grpc.SharedKernel.Exceptions;

public sealed class NotFoundException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);

public sealed class ValidationException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);

public sealed class BusinessException(
    string message,
    Exception? innerException = null)
    : Exception(message, innerException);