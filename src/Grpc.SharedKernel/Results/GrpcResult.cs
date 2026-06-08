using Grpc.Contracts;
using Grpc.SharedKernel.DTOs;

namespace Grpc.SharedKernel.Results;

public static class GrpcResult
{
    public static TResponse Success<TResponse, TData>(
        TData data,
        Func<TData, TResponse> responseFactory)
    {
        return responseFactory(data);
    }

    public static TResponse NotFound<TResponse>(
        Func<TResponse> responseFactory)
    {
        return responseFactory();
    }
    public static GrpcError Error(
        string code,
        string message,
        string? target = null)
    {
        return new GrpcError
        {
            Code = code,
            Message = message,
            Target = target ?? string.Empty
        };
    }

    public static GrpcResultMeta CreateMeta(
        string? correlationId = null,
        string? traceId = null)
    {
        return new GrpcResultMeta
        {
            CorrelationId = correlationId ?? Guid.NewGuid().ToString("N"),
            TraceId = traceId ?? Guid.NewGuid().ToString("N")
        };
    }

}