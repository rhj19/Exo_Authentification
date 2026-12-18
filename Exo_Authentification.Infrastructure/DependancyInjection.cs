using Exo_Authentification.Application.Interfaces;
using Exo_Authentification.Domain.Identity;
using Exo_Authentification.Domain.Interfaces;
using Exo_Authentification.Infrastructure.Identity;
using Exo_Authentification.Infrastructure.Persistance;
using Exo_Authentification.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Infrastructure
{
    public static class DependancyInjection 
    {
        public static IServiceCollection AddInfrastructure(
           this IServiceCollection services,
           IConfiguration configuration)
        {
            var connectionString =
            configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Connection string introuvable."
                );

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.Configure<JwtSetting>(
                configuration.GetSection("JwtSetting")
            );

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            services.AddScoped<IProduitRepositor, ProduitRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IRoleRepository, RoleRepository>();


            return services;
        }
    }
}
