using Exo_Authentification.Application.Features.Auth.Login.Commands;
using Exo_Authentification.Application.Interfaces;
using Exo_Authentification.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Exo_Authentification.Infrastructure.Identity
{
    public class JwtTokenGenerator(IOptions<JwtSetting> jwtSetting) : IJwtTokenGenerator
    {
        private readonly JwtSetting _jwtSettings = jwtSetting.Value;

        public LoginResponse GenerateToken(User user, string Name)
        {
            var claims = new List<Claim>
            {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, Name)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpirationMinutes
            );

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponse(accessToken, expiresAt);
        }
    }
}
