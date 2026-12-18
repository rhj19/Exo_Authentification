using Exo_Authentification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.CreateUser
{
    public record CreateUserResponse(Guid id, string userName, string email, string password)
    {
    }
}
