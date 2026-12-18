using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Infrastructure.Identity
{
    public class JwtSetting
    {
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience {  get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; }
    }
}
