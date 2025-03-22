using Common;
using Search.UseCases.Common;

namespace Search.UseCases.Features.GetSearchById;

public record GetSearchByIdResponse(
    GetSearchResponse? Entity,
    FailureType? FailureType = null,
    string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason)
{
    public GetSearchByIdResponse(FailureType? FailureType = null, string? FailureReason = null)
        : this(null, FailureType, FailureReason)
    {
    }
}