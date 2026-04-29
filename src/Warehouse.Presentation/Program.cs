using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Warehouse.Application;
using Warehouse.Infrastructure;
using Warehouse.Presentation.UI;

namespace Warehouse.Presentation;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        var menu = host.Services.GetRequiredService<ConsoleMenu>();
        await menu.RunAsync();
    }

    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddApplication();
                services.AddInfrastructure();

                services.AddSingleton<ConsoleMenu>();
                services.AddSingleton<ConsoleInputValidator>();
            });
}
