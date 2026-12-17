using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.UpdateUser
{
    public class UpdateUserCommande(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password {  get; set; } = string.Empty;
    }
}
