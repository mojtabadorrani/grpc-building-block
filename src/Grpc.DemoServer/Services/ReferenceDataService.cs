using Grpc.Contracts;
using Grpc.Core;
using Grpc.SharedKernel.DTOs;
using Grpc.SharedKernel.Results;

namespace Grpc.DemoServer.Services;

public class ReferenceDataGrpcService : ReferenceDataService.ReferenceDataServiceBase
{
    private readonly List<ReferenceDataDto> _data = new()
    {
        new ReferenceDataDto("1", "CODE1", "Data 1"),
        new ReferenceDataDto("2", "CODE2", "Data 2")
    };

    public override Task<GetReferenceDataResponse> GetById(GetByIdRequest request, ServerCallContext context)
    {
        var item = _data.FirstOrDefault(x => x.Id == request.Id);
        
        if (item is null)
        {
            return Task.FromResult(GrpcResult.NotFound(() => new GetReferenceDataResponse
            {
                Success = false,
                Errors =
                {
                    GrpcResult.Error(
                        GrpcErrorCodes.NotFound,
                        $"Reference data with Id '{request.Id}' was not found.",
                        nameof(request.Id))
                },
                Meta = GrpcResult.CreateMeta()
            }));
        }

        return Task.FromResult(GrpcResult.Success(item, data => new GetReferenceDataResponse
        {
            Success = true,
            Data = new ReferenceDataItem
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name
            },
            Meta = GrpcResult.CreateMeta()
        }));
    }

    public override Task<GetReferenceDataResponse> GetByCode(GetByCodeRequest request, ServerCallContext context)
    {
        var item = _data.FirstOrDefault(x => x.Code == request.Code);

        if (item is null)
        {
            return Task.FromResult(GrpcResult.NotFound(() => new GetReferenceDataResponse
            {
                Success = false,
                Errors =
                {
                    GrpcResult.Error(
                        GrpcErrorCodes.NotFound,
                        $"Reference data with Code '{request.Code}' was not found.",
                        nameof(request.Code))
                },
                Meta = GrpcResult.CreateMeta()
            }));
        }

        return Task.FromResult(GrpcResult.Success(item, data => new GetReferenceDataResponse
        {
            Success = true,
            Data = new ReferenceDataItem
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name
            },
            Meta = GrpcResult.CreateMeta()
        }));
    }
}