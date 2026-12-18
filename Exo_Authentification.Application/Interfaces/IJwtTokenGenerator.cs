using Exo_Authentification.Application.Features.Auth.Login.Commands;
using Exo_Authentification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        LoginResponse GenerateToken(User user, string Name);
    }
}
