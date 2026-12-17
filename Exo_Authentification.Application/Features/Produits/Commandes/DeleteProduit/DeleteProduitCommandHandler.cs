using Exo_Authentification.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Commandes.DeleteProduit
{
    public class DeleteProduitCommandHandler(IProduitRepositor produitRepositor, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteProduitCommande, bool>
    {
        public async Task<bool> Handle(DeleteProduitCommande request, CancellationToken cancellationToken)
        {
            var produit = await produitRepositor.GetProduitByIdAsync(request.Id);

            if(produit == null) 
                return false;

            await produitRepositor.DeleteProduitAsync(request.Id);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
