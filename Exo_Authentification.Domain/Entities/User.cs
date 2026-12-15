using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role {  get; set; } = "Client";

        public User(Guid id, string userName, string password, string email, string role)
        {
            Id = id;
            UserName = userName;
            Password = password;
            Email = email;
            Role = role;
        }

        public void Update(Guid id, string userName, string password, string email, string role)
        {
            Id = id;
            UserName = userName;
            Password = password;
            Email = email;
            Role = role;
        }
    }
}
