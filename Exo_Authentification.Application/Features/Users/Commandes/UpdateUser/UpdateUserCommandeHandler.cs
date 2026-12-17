using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.UpdateUser
{
    public class UpdateUserCommandeHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        : IRequestHandler <UpdateUserCommande, bool>
    {
        public async Task<bool> Handle(UpdateUserCommande request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUserByIdAsync(request.Id);

            if(user == null) 
                return false;

            user.Update(request.Id, request.UserName, request.Email, request.Password);

            await userRepository.UpdateUserAsync(user);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
