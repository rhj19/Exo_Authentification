using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.CreateProduit
{
    public record CreateProduitResponse(Guid id, string name, string type, decimal price);
}
