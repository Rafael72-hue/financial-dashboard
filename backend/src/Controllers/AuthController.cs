using backend.Models;
using backend.Interfaces;
using Microsoft.AspNetCore.Mvc;
using backend.Contracts.Auth;
using backend.Services;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(IAuthService authService, TokenService tokenService) : ControllerBase
    {

        [HttpPost("register")]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserResponse>> Post([FromBody] CreateUserRequest request, CancellationToken cancellationToken) {
            var response = await authService.CreateUserAsync(request, cancellationToken);

            return CreatedAtAction(nameof(Post), new { id = response.Id }, response);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken) {
            var response = await authService.LoginAsync(request, cancellationToken);
            var token = tokenService.GenerateToken(response.Id.ToString(), response.Email);
            
            return Ok(new LoginResponse(token));
        }

        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(typeof(LogoutResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LogoutResponse>> Logout (CancellationToken cancellationToken)
        {
            var jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            var exp = User.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

            if (string.IsNullOrWhiteSpace(jti) || !long.TryParse(exp, out var expSeconds))
            {
                return Unauthorized();
            }

            var revokedToken = new RevokedToken
            {
                Jti = jti,
                ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(expSeconds)
            };

            await tokenService.RevokeTokenAsync(revokedToken, cancellationToken);

            return Ok(new LogoutResponse("Logout realizado com sucesso."));
        }

        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserResponse>> UserInfo(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();
            
            var user = await authService.GetUserById(userId, cancellationToken);

            if (user is null)
                return NotFound();

            return Ok(new UserResponse(
                user.Id,
                user.Name,
                user.Email,
                user.CreatedAt,
                user.Active));
        }
    }

}