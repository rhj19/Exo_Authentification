using Exo_Authentification.API.Requests.Users;
using Exo_Authentification.Application.Features.Auth.Login.Commands;
using Exo_Authentification.Application.Features.Auth.Register.Commands;
using Exo_Authentification.Application.Features.Users.Commandes.CreateUser;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Exo_Authentification.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IMediator _mediator) : ControllerBase
    {
        

        // POST api/<AuthController>
        [HttpPost ("resister")]
        public async Task<IActionResult> createUser([FromBody] CreateUserRequest request)
        {
            RegisterCommand commande = new()
            {
                UserName = request.userName,
                Email = request.email,
                Password = request.password
            };

            Guid Id = await _mediator.Send(commande);

            return Created($"/API/User/{Id} ", Id);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        // PUT api/<AuthController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<AuthController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
