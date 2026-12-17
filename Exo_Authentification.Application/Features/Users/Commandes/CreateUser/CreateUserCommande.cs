using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.CreateUser
{
    public class CreateUserCommande : IRequest<Guid>
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Passeword {  get; set; } = string.Empty;
    }
}
