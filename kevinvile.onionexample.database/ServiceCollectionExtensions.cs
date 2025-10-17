using kevinvile.onionexample.application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace kevinvile.onionexample.database;

public static class ServiceCollectionExtensions
{
    //Note (kevin): we could pass down configuration to this from our presentation layer to implmement
    // connections to actual databases, etc.
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services)
    {
        services.AddDbContext<OnionExampleDbContext>(options =>
        {
            options.UseInMemoryDatabase("OnionExampleDb");
        });
        services.AddScoped<IJobWriteRepository, JobWriteRepository>();
        return services;

    }
}