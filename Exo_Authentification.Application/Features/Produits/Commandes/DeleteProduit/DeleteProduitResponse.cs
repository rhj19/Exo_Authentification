using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.DeleteProduit
{
    public record DeleteProduitResponse(Guid id, string name, string type, decimal price)
    {
    }
}
