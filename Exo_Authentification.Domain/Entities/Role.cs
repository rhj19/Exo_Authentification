using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<User> user { get; set; } = new List<User>();

        private Role() { }

        public Role(Guid id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
