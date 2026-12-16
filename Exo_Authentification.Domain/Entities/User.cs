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
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;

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
