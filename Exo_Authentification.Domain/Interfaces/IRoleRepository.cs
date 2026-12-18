using Exo_Authentification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Interfaces
{
    public interface IRoleRepository
    {
        Task<Role?> GetRoleAsync(String name);

        Task<Role?> GetRoleByIdAsync(Guid id);
    }
}
