using Exo_Authentification.Domain.Entities;
using Exo_Authentification.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Infrastructure.Persistance.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task<List<User>> GetUsersAsync()
        {
            return await context.User.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await context.User.FindAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(String email)
        {
            return await context.User.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUserAsync(User user)
        {
            await context.User.AddAsync(user);
        }

        public async Task UpdateUserAsync(User user)
        {
            context.User.Update(user);
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await context.User.FindAsync(id);

            if (user != null)
                context.User.Remove(user);
        }
    }
}
