using Grpc.Core;
using Grpc.Core.Interceptors;

namespace Grpc.BuildingBlock.Interceptors;

public sealed class GrpcExceptionHandlingInterceptor : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest,
            TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (Exception e)
        {
            var status = e switch
            {
                ArgumentException => StatusCode.InvalidArgument,
                KeyNotFoundException => StatusCode.NotFound,
                _ => StatusCode.Internal
            };
            throw new RpcException(new Status(status, e.Message));
        }
    }
}