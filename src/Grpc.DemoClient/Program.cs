using Grpc.BuildingBlock.Extensions;
using Grpc.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

AppContext.SetSwitch(
    "System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport",
    true);

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var services = new ServiceCollection();

services.AddGrpcBuildingBlock(configuration);

var provider = services.BuildServiceProvider();

var client =
    provider.GetRequiredService<
        ReferenceDataService.ReferenceDataServiceClient>();

var response = await client.GetByIdAsync(
    new GetByIdRequest
    {
        Id = "1"
    });

Console.WriteLine(
    $"Success: {response.Success}, Name: {response.Data?.Name}");

var response2 = await client.GetByCodeAsync(
    new GetByCodeRequest
    {
        Code = "CODE2"
    });

Console.WriteLine(
    $"Success: {response2.Success}, Name: {response2.Data?.Name}");