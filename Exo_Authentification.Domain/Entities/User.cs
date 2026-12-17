using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string UserName { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public Guid RoleId { get; private set; }
        public Role Role { get; private set; } = null!;

        private User() { }

        public User(Guid id, string userName, string password, string email, Role role, Guid roleId)
        {
            Id = id;
            UserName = userName;
            Password = password;
            Email = email;
            Role = role;
            RoleId = roleId;
        }

        public void Update(Guid id, string userName, string password, string email, Role role,Guid roleId )
        {
            Id = id;
            UserName = userName;
            Password = password;
            Email = email;
            Role = role;
            RoleId = roleId;
        }
    }
}
