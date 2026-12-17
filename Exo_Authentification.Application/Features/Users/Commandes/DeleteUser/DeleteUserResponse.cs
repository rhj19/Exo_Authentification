using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.DeleteUser
{
    public record DeleteUserResponse(Guid id, string userName, string password, string email)
    {
    }
}
