using Exo_Authentification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsersAsync();
        Task<User> GetByIdAsync(int id);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
    }
}
