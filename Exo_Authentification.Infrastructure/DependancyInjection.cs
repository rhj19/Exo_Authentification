using Exo_Authentification.Domain.Interfaces;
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

            services.AddScoped<IProduitRepositor, ProduitRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            

            return services;
        }
    }
}
