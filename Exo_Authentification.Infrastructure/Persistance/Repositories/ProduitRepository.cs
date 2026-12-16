using Exo_Authentification.Domain.Entities;
using Exo_Authentification.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Infrastructure.Persistance.Repositories
{
    public class ProduitRepository(AppDbContext context) : IProduitRepositor
    {
        public async Task<List<Produit>> GetProduitAsync()
        {
            return await context.Produit.ToListAsync();
        }

        public async Task<Produit?> GetProduitByIdAsync(Guid id)
        {
            return await context.Produit.FindAsync(id);
        }

        public async Task AddProduitAsync(Produit produit)
        {
            await context.Produit.AddAsync(produit);
        }

        public async Task UpdateProduitAsync(Produit produit)
        {
            context.Produit.Update(produit);
        }

        public async Task DeleteProduitAsync(Guid id)
        {
            var produit = await context.Produit.FindAsync(id);
            if (produit != null)
                context.Produit.Remove(produit);
        }
    }
}
