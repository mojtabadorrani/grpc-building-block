using Grpc.BuildingBlock.Extensions;
using Grpc.DemoServer.Services;

var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<Grpc.BuildingBlock.Interceptors.GrpcExceptionHandlingInterceptor>();
});
 
builder.Services.AddGrpcBuildingBlock();

var app = builder.Build();
 
app.MapGrpcService<ReferenceDataGrpcService>();
 
app.MapGet("/health", () => Results.Ok("Healthy"));

app.Run();