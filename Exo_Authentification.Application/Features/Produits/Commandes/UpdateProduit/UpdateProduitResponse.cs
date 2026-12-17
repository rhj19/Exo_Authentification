using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.UpdateProduit
{
    public record UpdateProduitResponse(Guid id, string name, string type, decimal price)
    {
    }
}
