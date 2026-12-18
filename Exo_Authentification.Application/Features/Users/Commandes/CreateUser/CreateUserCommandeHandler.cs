using Exo_Authentification.Application.Interfaces;
using Exo_Authentification.Domain.Entities;
using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.CreateUser
{
    public class CreateUserCommandeHandler(IUserRepository userRepository, IUnitOfWork unitOfWork, 
        IRoleRepository roleRepository, IPasswordHasher passwordHasher)
        : IRequestHandler<CreateUserCommande, Guid>
    {
        public async Task<Guid> Handle(CreateUserCommande request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var existEmail = await userRepository.GetUserByEmailAsync(email);

            if (existEmail != null)
                throw new InvalidOperationException("email déjà utiliser.");

            var role = await roleRepository.GetRoleAsync("Client");

            if (role == null)
                throw new InvalidOperationException("Role introuvable");

            var password = passwordHasher.HashPassword(request.Passeword);

            var user = new User(Guid.NewGuid(), request.UserName, email, password, role.Id);

            await userRepository.AddUserAsync(user);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}
