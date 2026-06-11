namespace Grpc.BuildingBlock.Abstractions;

public interface IGrpcResponseFactory
{
    TResponse Success<TResponse>(
        Action<TResponse> configure)
        where TResponse : class, new();

    TResponse NotFound<TResponse>(
        string message,
        string? target = null)
        where TResponse : class, new();

    TResponse ValidationError<TResponse>(
        string message,
        string? target = null)
        where TResponse : class, new();

    TResponse BusinessError<TResponse>(
        string message,
        string? target = null)
        where TResponse : class, new();

    TResponse InternalError<TResponse>(
        string message = "Internal server error")
        where TResponse : class, new();
}