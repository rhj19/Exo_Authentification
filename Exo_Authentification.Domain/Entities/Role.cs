using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "Client";
        public string Description { get; set; } = string.Empty;
        public List<User> user {  get; set; } = new List<User>();

        public Role(Guid id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }

        public void Update(Guid id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}
