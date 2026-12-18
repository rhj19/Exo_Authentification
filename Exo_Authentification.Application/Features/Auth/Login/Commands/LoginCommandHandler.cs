using Exo_Authentification.Application.Interfaces;
using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Auth.Login.Commands
{
    public class LoginCommandHandler(IUserRepository userRepository,IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator, IRoleRepository roleRepository)
        : IRequestHandler<LoginCommand, LoginResponse>
    {
        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await userRepository.GetUserByEmailAsync(email);

            if (user == null)
                throw new UnauthorizedAccessException("Email ou mot de passe incorrect.");

            var isPasswordValid = passwordHasher.VerifyPassword(request.Password,user.Password);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Email ou mot de passe incorrect.");

            var role = await roleRepository.GetRoleByIdAsync(user.RoleId);

            if (role == null)
                throw new InvalidOperationException("Le rôle de cet utilisateur est introuvable.");

            return jwtTokenGenerator.GenerateToken(user, role.Name);
        }
    }
}
