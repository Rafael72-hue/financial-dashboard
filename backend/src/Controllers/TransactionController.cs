using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using backend.Contracts;
using backend.Enums;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/transactions")]
    [ApiController]
    public class TransactionController(ITransactionsService transactionsService) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Transaction>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to,
            [FromQuery] int? accountId,
            [FromQuery] int? categoryId,
            [FromQuery] TransactionType? type,
            [FromQuery] TransactionStatus? status,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            if ((page.HasValue && page.Value < 1) || (pageSize.HasValue && (pageSize.Value < 1 || pageSize.Value > 100)))
                return BadRequest(new ApiResponse<object>("Os parâmetros de paginação devem ter página maior que zero e tamanho entre 1 e 100."));
            if (from.HasValue && to.HasValue && from.Value > to.Value)
                return BadRequest(new ApiResponse<object>("A data inicial deve ser anterior ou igual à data final."));

            var transactions = await transactionsService.GetTransactionsByUserAsync(
                userId, from, to, accountId, categoryId, type, status, page, pageSize, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<Transaction>>(
                "Movimentações carregadas com sucesso.", transactions));
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<Transaction>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] Transaction transaction, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            try
            {
                var created = await transactionsService.CreateTransactionAsync(userId, transaction, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    new ApiResponse<Transaction>("Movimentação criada com sucesso.", created));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ApiResponse<object>(exception.Message));
            }
        }

        [Authorize]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<Transaction>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var transaction = await transactionsService.GetTransactionByIdAsync(userId, id, cancellationToken);
            if (transaction is null)
                return NotFound(new ApiResponse<object>("A movimentação não foi encontrada para este usuário."));

            return Ok(new ApiResponse<Transaction>("Movimentação carregada com sucesso.", transaction));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<Transaction>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] Transaction transaction, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            try
            {
                var updated = await transactionsService.UpdateTransactionAsync(userId, id, transaction, cancellationToken);
                if (updated is null)
                    return NotFound(new ApiResponse<object>("A movimentação não foi encontrada para este usuário."));

                return Ok(new ApiResponse<Transaction>("Movimentação atualizada com sucesso.", updated));
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ApiResponse<object>(exception.Message));
            }
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            if (!await transactionsService.DeleteTransactionAsync(userId, id, cancellationToken))
                return NotFound(new ApiResponse<object>("A movimentação não foi encontrada para este usuário."));

            return Ok(new ApiResponse<object>("Movimentação removida com sucesso."));
        }

        private bool TryGetUserId(out Guid userId) =>
            Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out userId);
    }
}
