using Grpc.Contracts;

namespace Grpc.BuildingBlock.Abstractions;

public interface IReferenceDataService
{
    Task<GetReferenceDataResponse> GetByIdAsync(GetByIdRequest request, CancellationToken cancellationToken = default);
    
    Task<GetReferenceDataResponse> GetByCodeAsync(GetByCodeRequest request, CancellationToken cancellationToken = default);
}