using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        RegisterHandlersFromAssembly(services, typeof(ApplicationServiceExtensions).Assembly);
        return services;
    }

    private static void RegisterHandlersFromAssembly(IServiceCollection services, Assembly assembly)
    {
        var handlers = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } &&
                           type.Name.EndsWith("Handler", StringComparison.Ordinal));

        foreach (var handler in handlers)
            services.AddScoped(handler);
    }
}