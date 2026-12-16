using Exo_Authentification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Interfaces
{
    public interface IProduitRepositor
    {
        Task<List<Produit>> GetProduitAsync();
        Task<Produit?> GetProduitByIdAsync(Guid Id);
        Task AddProduitAsync(Produit Produit);
        Task UpdateProduitAsync(Produit Produit);
        Task DeleteProduitAsync(Guid Id);
    }
}
