using Exo_Authentification.Application.Features.Produits.Queries.GetProduit;
using Exo_Authentification.Domain.Interfaces;
using Exo_Authentification.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.CreateProduit
{
    public class CreateProduitCommandeHandler(IProduitRepositor produitRepositor, IUnitOfWork unitOfWork)
        : IRequestHandler<CreateProduitCommande,  Guid>
    {
        public async Task<Guid> Handle(CreateProduitCommande request, CancellationToken cancellationToken)
        {
            var produit = new Produit(Guid.NewGuid(), request.Name, request.Type, request.Price);

            await produitRepositor.AddProduitAsync(produit);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return produit.Id;
        }
    }
}
