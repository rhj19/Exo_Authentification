using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Queries.GetProduitById
{
    public class GetProduitByIdQueryHandler(IProduitRepositor produitRepositor)
        : IRequestHandler<GetProduitByIdQuery, GetProduitByIdResponse>
    {
        public async Task<GetProduitByIdResponse> Handle(GetProduitByIdQuery request, CancellationToken cancellationToken)
        {
            var produit = await produitRepositor.GetProduitByIdAsync(request.Id);

            if (produit is null)
                return null!;

            return new GetProduitByIdResponse(
                produit.Id,
                produit.Name,
                produit.Type,
                produit.Price
            );
        }
    }
}
