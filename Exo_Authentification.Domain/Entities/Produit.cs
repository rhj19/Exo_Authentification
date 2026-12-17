using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Entities
{
    public class Produit
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type {  get; set; } = string.Empty;
        public decimal Price { get; set; }

        private Produit() { }

        public Produit(Guid id, string name, string type, decimal price)
        {
            Id = id;
            Name = name;
            Type = type; 
            Price = price;
        }

        public void Update(Guid id, string name, string type, decimal price)
        {
            Id = id;
            Name = name;
            Type = type;
            Price = price;
        }
    }
}
