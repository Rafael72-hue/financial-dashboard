using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using backend.Contracts;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/transfers")]
    [ApiController]
    public class TransfersController(ITransfersService transfersService) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<Transfer>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] Transfer transfer, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            try
            {
                var created = await transfersService.CreateTransferAsync(userId, transfer, cancellationToken);
                return StatusCode(StatusCodes.Status201Created,
                    new ApiResponse<Transfer>("Transferência criada com sucesso.", created));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ApiResponse<object>(exception.Message));
            }
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Transfer>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var transfers = await transfersService.GetTransfersByUserAsync(userId, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<Transfer>>(
                "Transferências carregadas com sucesso.", transfers));
        }

        private bool TryGetUserId(out Guid userId) =>
            Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out userId);
    }
}
