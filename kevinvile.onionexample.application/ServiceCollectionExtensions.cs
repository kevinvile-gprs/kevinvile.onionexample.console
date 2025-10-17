using Microsoft.Extensions.DependencyInjection;

namespace kevinvile.onionexample.application;

public static class ServiceCollectionExtensions
{
    //Note (kevin): Alternatively, this could be put into the presentation layer (API, console, function, etc.) so that
    // our application doesn't care about what DI framework or what Mediator libary we are using
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly));
        return services;
    }
}
