using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class Installer
{
    public static IServiceCollection Install(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        
        return services;
    }
}