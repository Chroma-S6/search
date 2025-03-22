using FluentValidation;
using MediatR;

namespace Search.UseCases.Features.GetSearchById;

public record GetSearchByIdRequest(Guid Id) : IRequest<GetSearchByIdResponse>;

public class GetSearchByIdRequestValidator : AbstractValidator<GetSearchByIdRequest>
{
    public GetSearchByIdRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
    }
}