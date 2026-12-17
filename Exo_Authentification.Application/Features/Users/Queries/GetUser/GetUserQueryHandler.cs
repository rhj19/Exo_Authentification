using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Users.Queries.GetUser
{
    public class GetUserQueryHandler(IUserRepository userRepository)
        : IRequestHandler<GetUserQuery, List<GetUserResponse>>
    {
        public async Task<List<GetUserResponse>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUsersAsync();

            return user.Select(u => new GetUserResponse(
                u.Id,
                u.UserName,
                u.Password,
                u.Email
            )).ToList();
        }
    }
}
