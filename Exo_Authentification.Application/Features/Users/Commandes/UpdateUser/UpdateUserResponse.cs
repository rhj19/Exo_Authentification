using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Commandes.UpdateUser
{
    public record UpdateUserResponse(Guid id, string userName, string password, string email)
    {
    }
}
