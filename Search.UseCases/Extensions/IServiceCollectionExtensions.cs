using Common.Validation;
using FluentValidation;
using Search.UseCases.Common;
using Search.UseCases.Features.GetSearchById;
using Microsoft.Extensions.DependencyInjection;

namespace Search.UseCases.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddLogic(this IServiceCollection collection)
    {
        collection.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblyContaining<GetSearchByIdHandler>();
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        collection.AddValidatorsFromAssemblyContaining<GetSearchResponse>();
        return collection;
    }
}