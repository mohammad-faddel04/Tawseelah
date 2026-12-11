using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Tawseelah.Application.Abstractions;
using Tawseelah.Domain.Services;
using Tawseelah.Domain.ValueObjects;

namespace Tawseelah.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // 1. Scan this assembly for all Command, Query, and Domain Event handlers,
        //    and plug ValidationBehavior into the MediatR pipeline
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        // 2. Scan this assembly for all AbstractValidator<T> classes
        services.AddValidatorsFromAssembly(assembly);

        // 3. Register pure, stateless Domain Services
        services.AddSingleton<IFareCalculator, FareCalculator>();
        services.AddSingleton<IRideMatchingService, RideMatchingService>();

        services.AddSingleton(_ => new CancellationPolicy(
            Money.Create(2m).Value,
            TimeSpan.FromMinutes(5)));

        return services;
    }
}