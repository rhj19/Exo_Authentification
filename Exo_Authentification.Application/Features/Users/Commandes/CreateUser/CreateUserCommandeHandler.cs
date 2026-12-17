using Exo_Authentification.Domain.Interfaces;
using Exo_Authentification.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.CreateUser
{
    public class CreateUserCommandeHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<CreateUserCommande, Guid>
    {
        public async Task<Guid> Handle(CreateUserCommande request, CancellationToken cancellationToken)
        {
            var user = new User(Guid.NewGuid(), request.UserName, request.Email, request.Passeword);

            await userRepository.AddUserAsync(user);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}
