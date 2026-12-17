using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Queries.GetUser
{
    public class GetUserQuery : IRequest<List<GetUserResponse>>
    {
    }
}
