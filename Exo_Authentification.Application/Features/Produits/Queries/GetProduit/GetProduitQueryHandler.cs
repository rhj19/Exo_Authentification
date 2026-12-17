using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Queries.GetProduit
{
    internal class GetProduitQueryHandler(IProduitRepositor produitRepositor)
        : IRequestHandler<GetProduitQuery, List<GetProduitResponse>>
    {
        public async Task<List<GetProduitResponse>> Handle(GetProduitQuery request, CancellationToken cancellationToken)
        {
            var produit = await produitRepositor.GetProduitAsync();

            return produit.Select(p => new GetProduitResponse(
                p.Id,    
                p.Name,
                p.Type,
                p.Price
            )).ToList();
        }
    }
}
