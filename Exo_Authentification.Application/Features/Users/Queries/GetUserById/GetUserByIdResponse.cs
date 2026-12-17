using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Queries.GetUserById
{
    public record GetUserByIdResponse(Guid id, string userName, string password, string email)
    {
    }
}
