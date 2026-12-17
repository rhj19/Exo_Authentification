using Exo_Authentification.API.Requests.Users;
using Exo_Authentification.Application.Features.Users.Commandes.CreateUser;
using Exo_Authentification.Application.Features.Users.Commandes.DeleteUser;
using Exo_Authentification.Application.Features.Users.Commandes.UpdateUser;
using Exo_Authentification.Application.Features.Users.Queries.GetUser;
using Exo_Authentification.Application.Features.Users.Queries.GetUserById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Exo_Authentification.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator _mediator) : ControllerBase
    {
        // GET: api/<UserController>
        [HttpGet]
        public async Task<IActionResult> GetUser([FromQuery] GetUserQuery query)
        {
            var reponse = await _mediator.Send(query);

            return Ok(reponse);
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] GetUserByIdQuery query)
        {
            var user = await _mediator.Send(query);

            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // POST api/<UserController>
        [HttpPost]
        public async Task<IActionResult>  createUser([FromBody] CreateUserRequest request)
        {
            CreateUserCommande commande = new()
            {
                UserName = request.userName,
                Email = request.email,
                Passeword = request.password
            };

            Guid Id = await _mediator.Send(commande);

            return Created($"/API/User/{Id} ", Id);
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser([FromRoute] Guid id, [FromBody] UpdateUserRequest request)
        {
            UpdateUserCommande commande = new(id)
            {
                UserName = request.userName,
                Email = request.email,
                Password    = request.password
            };

            await _mediator.Send(commande);

            return Ok(commande);
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
        {
            bool found = await _mediator.Send(new DeleteUserCommande (id));

            if(!found)
                return NotFound();
            return NoContent();
        }
    }
}
