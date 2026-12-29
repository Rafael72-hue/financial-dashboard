using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using backend.Contracts;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class FinancialAccountController(IFinancialAccountService accountService) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<FinancialAccount>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var accounts = await accountService.GetAllAccountsByUserAsync(userId, cancellationToken);
            return Ok(new ApiResponse<IReadOnlyList<FinancialAccount>>(
                "Contas financeiras carregadas com sucesso.", accounts));
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<FinancialAccount>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create([FromBody] FinancialAccount account, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            if (!IsValid(account))
                return BadRequest(new ApiResponse<object>("Informe nome, moeda válida e saldo inicial não negativo."));

            var created = await accountService.CreateAccountAsync(userId, account, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                new ApiResponse<FinancialAccount>("Conta financeira criada com sucesso.", created));
        }

        [Authorize]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FinancialAccount>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var account = await accountService.GetAccountByIdAsync(userId, id, cancellationToken);
            if (account is null)
                return NotFound(new ApiResponse<object>("A conta não foi encontrada para este usuário."));

            return Ok(new ApiResponse<FinancialAccount>("Conta financeira carregada com sucesso.", account));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<FinancialAccount>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] FinancialAccount account, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            if (!IsValid(account))
                return BadRequest(new ApiResponse<object>("Informe nome, moeda válida e saldo inicial não negativo."));

            var updated = await accountService.UpdateAccountAsync(userId, id, account, cancellationToken);
            if (updated is null)
                return NotFound(new ApiResponse<object>("A conta não foi encontrada para este usuário."));

            return Ok(new ApiResponse<FinancialAccount>("Conta financeira atualizada com sucesso.", updated));
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));
            if (!await accountService.DeactivateAccountAsync(userId, id, cancellationToken))
                return NotFound(new ApiResponse<object>("A conta não foi encontrada para este usuário."));

            return Ok(new ApiResponse<object>("Conta financeira desativada com sucesso."));
        }

        private bool TryGetUserId(out Guid userId) =>
            Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out userId);

        private static bool IsValid(FinancialAccount account) =>
            !string.IsNullOrWhiteSpace(account.Name) &&
            account.Name.Trim().Length <= 100 &&
            account.CurrencyCode is { Length: 3 };
    }
}
