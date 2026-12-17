using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.UpdateProduit
{
    public class UpdateProduitCommande(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
    }
}
