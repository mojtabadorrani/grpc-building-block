using Grpc.Contracts;
using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Grpc.BuildingBlock.Extensions;

public static class DependencyExtension
{
    public static IServiceCollection AddReferenceDataClient(this IServiceCollection services, string address)
    {
        services.AddSingleton(provider =>
        {
            var channel = GrpcChannel.ForAddress(address);
            return new ReferenceDataService.ReferenceDataServiceClient(channel);
        });

        return services;
    }
}