using Exo_Authentification.Domain.Entities;
using Exo_Authentification.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Infrastructure.Persistance.Repositories
{
    public class RoleRepository(AppDbContext context) : IRoleRepository
    {
        public async Task<Role?> GetRoleAsync(string name)
        {
            return await context.Role.FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task<Role?> GetRoleByIdAsync(Guid id)
        {
            return await context.Role.FindAsync(id);
        }
    }
}
