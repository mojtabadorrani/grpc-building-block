using Grpc.BuildingBlock.Abstractions;
using Grpc.BuildingBlock.Interceptors;
using Grpc.BuildingBlock.Options;
using Grpc.BuildingBlock.Results;
using Grpc.Contracts;
using Grpc.Net.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Grpc.BuildingBlock.Extensions;

public static class DependencyExtension
{
    public static IServiceCollection AddGrpcBuildingBlock(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<GrpcClientOptions>()
            .Bind(configuration.GetSection(GrpcClientOptions.SectionName))
            .Validate(options =>
                    !string.IsNullOrWhiteSpace(options.ReferenceData.Address),
                "GrpcClients:ReferenceData:Address is required.")
            .Validate(options =>
                    options.ReferenceData.DeadlineSeconds > 0,
                "GrpcClients:ReferenceData:DeadlineSeconds must be greater than zero.")
            .ValidateOnStart();

        services.AddSingleton<GrpcExceptionHandlingInterceptor>();
        services.AddSingleton<IGrpcResponseFactory, GrpcResponseFactory>();
        
        services.AddSingleton(sp =>
        {
            var options = configuration
                              .GetSection(GrpcClientOptions.SectionName)
                              .Get<GrpcClientOptions>()
                          ?? throw new InvalidOperationException("GrpcClients configuration section is missing.");

            if (string.IsNullOrWhiteSpace(options.ReferenceData.Address))
                throw new InvalidOperationException("GrpcClients:ReferenceData:Address is required.");

            var channel = GrpcChannel.ForAddress(options.ReferenceData.Address);

            return new ReferenceDataService.ReferenceDataServiceClient(channel);
        });

        return services;
    }
}