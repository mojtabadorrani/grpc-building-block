using Grpc.BuildingBlock.Interceptors;
using Microsoft.Extensions.DependencyInjection;

namespace Grpc.BuildingBlock.Extensions;

public static class ServiceCollectionExtension 
{
    public static IServiceCollection AddGrpcBuildingBlock(this IServiceCollection services)
    {
        services.AddSingleton<GrpcExceptionHandlingInterceptor>();
         
        return services;
    }
}