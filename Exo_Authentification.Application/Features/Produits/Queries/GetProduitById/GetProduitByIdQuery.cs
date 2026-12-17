using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Queries.GetProduitById
{
    public class GetProduitByIdQuery : IRequest<GetProduitByIdResponse>
    {
        public Guid Id { get; set; }
    }
}
