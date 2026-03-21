using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class Installer
{
    public static IServiceCollection Install(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AuthDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("ConnectionString")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ILoginPolicyRepository, LoginPolicyRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ILoginPolicyUpdater, LoginPolicyUpdater>();
        services.AddScoped<IPasswordHasher, Argon2Hasher>();
        
        return services;
    }
}