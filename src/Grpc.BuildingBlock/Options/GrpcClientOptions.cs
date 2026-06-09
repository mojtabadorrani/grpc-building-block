namespace Grpc.BuildingBlock.Options;

public sealed class GrpcClientOptions
{
    public const string SectionName = "GrpcClients";
    public ReferenceDataClientOptions ReferenceData { get; init; } = new();
}

public sealed class ReferenceDataClientOptions
{
    public string Address { get; init; } = string.Empty;

    public int DeadlineSeconds { get; init; } = 5;
}