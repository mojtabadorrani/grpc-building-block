namespace Grpc.SharedKernel.Exceptions;

public class GrpcValidationException(string message) : Exception(message);