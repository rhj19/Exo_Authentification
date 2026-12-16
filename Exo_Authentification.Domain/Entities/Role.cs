using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "Client";
        public List<User> user {  get; set; } = new List<User>();

    }
}
