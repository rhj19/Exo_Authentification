using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Queries.GetProduitById
{
    public record GetProduitByIdResponse(Guid id, string name, string type, decimal price);
}
