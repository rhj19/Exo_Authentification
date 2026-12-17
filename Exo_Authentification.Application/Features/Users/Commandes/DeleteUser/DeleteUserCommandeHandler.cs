using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.DeleteUser
{
    public class DeleteUserCommandeHandler(IUserRepository userRepository)
        : IRequestHandler<DeleteUserCommande, bool>
    {
        public async Task<bool> Handle(DeleteUserCommande request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUserByIdAsync(request.Id);

            if(user == null) 
                return false;

            await userRepository.DeleteUserAsync(request.Id);

            return true;
        }
    }
}
