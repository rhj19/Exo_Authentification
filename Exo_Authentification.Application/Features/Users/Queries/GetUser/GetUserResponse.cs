using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Queries.GetUser
{
    public record GetUserResponse(Guid id, string userName, string password, string email)
    {
    }
}
