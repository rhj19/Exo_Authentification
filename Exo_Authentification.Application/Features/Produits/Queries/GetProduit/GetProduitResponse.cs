using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Queries.GetProduit
{
    public record GetProduitResponse(Guid id, string name, string type, decimal price);
}
