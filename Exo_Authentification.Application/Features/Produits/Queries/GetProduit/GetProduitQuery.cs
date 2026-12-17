using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Application.Features.Produits.Queries.GetProduit
{
    public class GetProduitQuery : IRequest<List<GetProduitResponse>>;
}
