using Grpc.BuildingBlock.Extensions;
using Grpc.Contracts;
using Microsoft.Extensions.DependencyInjection;

AppContext.SetSwitch(
    "System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport",
    true);

var services = new ServiceCollection();
services.AddReferenceDataClient("http://localhost:7001");

var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<ReferenceDataService.ReferenceDataServiceClient>();

var response = await client.GetByIdAsync(new GetByIdRequest { Id = "1" });
Console.WriteLine($"Success: {response.Success}, Name: {response.Data?.Name}");

var response2 = await client.GetByCodeAsync(new GetByCodeRequest { Code = "CODE2" });
Console.WriteLine($"Success: {response2.Success}, Name: {response2.Data?.Name}");