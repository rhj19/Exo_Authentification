using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.UpdateProduit
{
    public class UpdatePreoduitCommandeHandler(IProduitRepositor produitRepositor)
        : IRequestHandler<UpdateProduitCommande, bool>
    {
        public async Task<bool> Handle(UpdateProduitCommande Request, CancellationToken cancellationToken)
        {
            var produit = await produitRepositor.GetProduitByIdAsync(Request.Id);

            if(produit == null)
                return false;

            await produitRepositor.DeleteProduitAsync(Request.Id);

            return true;
        }
    }
}
