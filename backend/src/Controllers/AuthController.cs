using backend.Models;
using backend.Interfaces;
using Microsoft.AspNetCore.Mvc;
using backend.Contracts.Auth;
using backend.Contracts;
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
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Post([FromBody] CreateUserRequest request, CancellationToken cancellationToken) {
            try
            {
                var response = await authService.CreateUserAsync(request, cancellationToken);
                return StatusCode(StatusCodes.Status201Created,
                    new ApiResponse<UserResponse>("Conta criada com sucesso.", response));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ApiResponse<object>(exception.Message));
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new ApiResponse<object>(exception.Message));
            }
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken) {
            try
            {
                var response = await authService.LoginAsync(request, cancellationToken);
                var token = tokenService.GenerateToken(response.Id.ToString(), response.Email);
                return Ok(new ApiResponse<LoginResponse>("Autenticação realizada com sucesso.", new LoginResponse(token)));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ApiResponse<object>(exception.Message));
            }
            catch (UnauthorizedAccessException exception)
            {
                return Unauthorized(new ApiResponse<object>(exception.Message));
            }
        }

        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(typeof(ApiResponse<LogoutResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout (CancellationToken cancellationToken)
        {
            var jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            var exp = User.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

            if (string.IsNullOrWhiteSpace(jti) || !long.TryParse(exp, out var expSeconds))
            {
                return Unauthorized(new ApiResponse<object>("O token não contém identificador ou validade reconhecidos."));
            }

            var revokedToken = new RevokedToken
            {
                Jti = jti,
                ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(expSeconds)
            };

            await tokenService.RevokeTokenAsync(revokedToken, cancellationToken);

            return Ok(new ApiResponse<LogoutResponse>("Sessão encerrada e token revogado com sucesso.",
                new LogoutResponse("Logout realizado com sucesso.")));
        }

        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UserInfo(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            
            var user = await authService.GetUserById(userId, cancellationToken);

            if (user is null)
                return NotFound(new ApiResponse<object>("O usuário autenticado não foi encontrado."));

            return Ok(new ApiResponse<UserResponse>("Dados do usuário carregados com sucesso.", new UserResponse(
                user.Id,
                user.Name,
                user.Email,
                user.CreatedAt,
                user.Active)));
        }
    }

}