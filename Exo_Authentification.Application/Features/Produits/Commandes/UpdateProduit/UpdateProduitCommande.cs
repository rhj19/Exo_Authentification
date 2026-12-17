using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.UpdateProduit
{
    public class UpdateProduitCommande(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
        public string Name { get; set; } = string.Empty;
        public string Type {  get; set; } = string.Empty;
        public string Price {  get; set; } = string.Empty;
    }
}
