using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Tawseelah.Infrastructure.Persistence;
using Tawseelah.Infrastructure.Persistence.Interceptors;
using Tawseelah.Application.Abstractions;
using Tawseelah.Infrastructure.Persistence.Repositories;
using Tawseelah.Infrastructure.External;
using Tawseelah.Infrastructure.Authentication;

namespace Tawseelah.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddPersistence(services, configuration);
        AddPayments(services, configuration);
        AddExternalServices(services);
        AddJwtTokenGeneration(services, configuration);

        return services;
    }

    private static void AddPersistence(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddScoped<PublishDomainEventsInterceptor>();
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<PublishDomainEventsInterceptor>();
            options.UseNpgsql(connectionString)
                .AddInterceptors(interceptor);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRideRepository, RideRepository>();
        services.AddScoped<IRiderRepository, RiderRepository>();
        services.AddScoped<IDriverRepository, DriverRepository>();
        services.AddScoped<IVehicleCategoryRepository, VehicleCategoryRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<ISupportTicketRepository, SupportTicketRepository>();
        services.AddScoped<IRiderReadPort, RiderReadPort>();
        services.AddScoped<IDriverReadPort, DriverReadPort>();
    }

    private static void AddPayments(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var paymentSection = configuration.GetSection(PaymentOptions.SectionName);
        services.AddOptions<PaymentOptions>()
            .Bind(paymentSection)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Provider),
                "Payment:Provider must be configured.")
            .ValidateOnStart();

        var provider = paymentSection[nameof(PaymentOptions.Provider)] ?? "Mock";
        if (string.Equals(provider, "Mock", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IPaymentGateway, MockPaymentGateway>();
            return;
        }

        throw new InvalidOperationException(
            $"Payment provider '{provider}' is not implemented.");
    }

    private static void AddExternalServices(IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IRoutingService, HaversineRoutingService>();
        services.AddSingleton<IDriverLocationCache, InMemoryDriverLocationCache>();
    }

    private static void AddJwtTokenGeneration(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Issuer),
                "Jwt:Issuer is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Audience),
                "Jwt:Audience is required.")
            .Validate(options => options.SigningKey is { Length: >= 32 },
                "Jwt:SigningKey must contain at least 32 characters.")
            .Validate(options => options.ExpirationMinutes > 0,
                "Jwt:ExpirationMinutes must be greater than zero.")
            .ValidateOnStart();

        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
    }
}