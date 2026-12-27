using backend.Models;
using backend.Interfaces;
using Microsoft.AspNetCore.Mvc;
using backend.Contracts.Auth;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(IAuthService authService) : ControllerBase
    {

        [HttpPost(Name="CreateUser")]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserResponse>> Post([FromBody] CreateUserRequest request, CancellationToken cancellationToken) {
            var response = await authService.CreateUserAsync(request, cancellationToken);

            return CreatedAtAction(nameof(Post), new { id = response.Id }, response);
        }
    }

}