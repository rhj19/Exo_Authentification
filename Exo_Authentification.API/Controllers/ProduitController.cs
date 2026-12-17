using Exo_Authentification.API.Requests.Produits;
using Exo_Authentification.API.Requests.Users;
using Exo_Authentification.Application.Features.Produits.Commandes.CreateProduit;
using Exo_Authentification.Application.Features.Produits.Commandes.DeleteProduit;
using Exo_Authentification.Application.Features.Produits.Commandes.UpdateProduit;
using Exo_Authentification.Application.Features.Produits.Queries.GetProduit;
using Exo_Authentification.Application.Features.Produits.Queries.GetProduitById;
using Exo_Authentification.Application.Features.Users.Commandes.CreateUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Exo_Authentification.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduitController(IMediator _mediator) : ControllerBase
    {
        // GET: api/<ProduitController>
        [HttpGet]
        public async Task<IActionResult> GetProduit([FromQuery] GetProduitQuery query)
        {
            var reponse = await _mediator.Send(query);

            return Ok(reponse);
        }

        // GET api/<ProduitController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduitById([FromRoute] GetProduitByIdQuery query)
        {
            var produit = await _mediator.Send(query);

            if (produit == null)
                return NotFound();
            return Ok(produit);
        }

        // POST api/<ProduitController>
        [HttpPost]
        public async Task<IActionResult> CreateProduit([FromBody] CreateProduitRequest request)
        {
            CreateProduitCommande commande = new()
            {
                 Name = request.name,
                 Type = request.type,
                 Price = request.price
            };

            Guid Id = await _mediator.Send(commande);

            return Created($"/API/User/{Id} ", Id);
        }

        // PUT api/<ProduitController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduit([FromRoute] Guid id, [FromBody] UpdateProduitRequest request)
        {
            UpdateProduitCommande commande = new(id)
            {
                Name = request.name,
                Type=request.type,
                Price=request.price
            };

            await _mediator.Send(commande);

            return Ok(commande);
        }

        // DELETE api/<ProduitController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduit([FromRoute] Guid id)
        {
            bool found = await _mediator.Send(new DeleteProduitCommande(id));

            if (!found)
                return NotFound();
            return NoContent();
        }
    }
}
