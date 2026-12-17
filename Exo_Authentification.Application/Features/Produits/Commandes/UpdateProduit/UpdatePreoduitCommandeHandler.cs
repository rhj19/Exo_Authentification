using Exo_Authentification.Domain.Interfaces;
using Exo_Authentification.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.UpdateProduit
{
    public class UpdatePreoduitCommandeHandler(IProduitRepositor produitRepositor, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateProduitCommande, bool>
    {
        public async Task<bool> Handle(UpdateProduitCommande Request, CancellationToken cancellationToken)
        {
            var produit = await produitRepositor.GetProduitByIdAsync(Request.Id);

            if(produit == null)
                return false;

            produit.Update(Request.Id, Request.Name, Request.Type, Request.Price);

            await produitRepositor.UpdateProduitAsync(produit);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
