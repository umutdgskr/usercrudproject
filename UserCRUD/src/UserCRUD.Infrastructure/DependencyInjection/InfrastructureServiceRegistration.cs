using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserCRUD.Application.Interfaces;
using UserCRUD.Infrastructure.Persistence.Context;
using UserCRUD.Infrastructure.Persistence.Repositories;

namespace UserCRUD.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAppUserRepository, AppUserRepository>();

        return services;
    }
}