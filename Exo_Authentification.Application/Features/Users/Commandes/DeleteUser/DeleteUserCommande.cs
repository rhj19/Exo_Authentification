using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.DeleteUser
{
    public class DeleteUserCommande(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
    }
}
