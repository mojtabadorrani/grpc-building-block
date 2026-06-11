using System.Collections;
using Grpc.BuildingBlock.Abstractions;
using Grpc.Contracts;
using Grpc.SharedKernel.Results;

namespace Grpc.BuildingBlock.Results;

public sealed class GrpcResponseFactory : IGrpcResponseFactory
{
    public TResponse Success<TResponse>(Action<TResponse> configure) where TResponse : class, new()
    {
        var response = new TResponse();

        SetSuccess(response, true);
        SetMeta(response);

        configure(response);

        return response;
    }

    public TResponse NotFound<TResponse>(string message, string? target = null) where TResponse : class, new()
    {
        return Error<TResponse>(
            GrpcErrorCodes.NotFound,
            message,
            target);
    }

    public TResponse ValidationError<TResponse>(string message, string? target = null) where TResponse : class, new()
    {
        return Error<TResponse>(
            GrpcErrorCodes.ValidationError,
            message,
            target);
    }

    public TResponse BusinessError<TResponse>(string message, string? target = null) where TResponse : class, new()
    {
        return Error<TResponse>(
            GrpcErrorCodes.BusinessError,
            message,
            target);
    }

    public TResponse InternalError<TResponse>(string message = "Internal server error") where TResponse : class, new()
    {
        return Error<TResponse>(
            GrpcErrorCodes.InternalError,
            message);
    }

    private static TResponse Error<TResponse>(
        string code,
        string message,
        string? target = null)
        where TResponse : class, new()
    {
        var response = new TResponse();

        SetSuccess(response, false);
        SetMeta(response);
        AddError(response, code, message, target);

        return response;
    }

    private static void SetSuccess<TResponse>(
        TResponse response,
        bool value)
        where TResponse : class
    {
        var property = typeof(TResponse).GetProperty("Success");

        property?.SetValue(response, value);
    }

    private static void SetMeta<TResponse>(
        TResponse response)
        where TResponse : class
    {
        var property = typeof(TResponse).GetProperty("Meta");

        property?.SetValue(response, GrpcResult.CreateMeta());
    }

    private static void AddError<TResponse>(
        TResponse response,
        string code,
        string message,
        string? target)
        where TResponse : class
    {
        var property = typeof(TResponse).GetProperty("Errors");

        if (property?.GetValue(response) is not IList errors)
            return;

        errors.Add(new GrpcError
        {
            Code = code,
            Message = message,
            Target = target ?? string.Empty
        });
    }
}