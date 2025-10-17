using kevinvile.onionexample.application;
using kevinvile.onionexample.database;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace kevinvile.onionexample.console;

internal class Program
{
    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder()
        .ConfigureServices((context, services) =>
        {
            services.AddApplicationServices();
            services.AddDatabaseServices();
            services.AddScoped<Application>();
        })
        .Build();

        using var scope = host.Services.CreateScope();
        var app = scope.ServiceProvider.GetRequiredService<Application>();
        await app.Run(args);
    }
}

