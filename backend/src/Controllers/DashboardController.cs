using backend.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        [Authorize]
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status501NotImplemented)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public IActionResult GetSummary() =>
            StatusCode(StatusCodes.Status501NotImplemented,
                new ApiResponse<object>("O resumo requer regras de negócio do dashboard, fora do CRUD básico."));

        [Authorize]
        [HttpGet("cash-flow")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status501NotImplemented)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public IActionResult GetCashFlow() =>
            StatusCode(StatusCodes.Status501NotImplemented,
                new ApiResponse<object>("O fluxo de caixa requer regras de negócio fora do CRUD básico."));

        [Authorize]
        [HttpGet("expenses-by-category")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status501NotImplemented)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public IActionResult GetExpensesByCategory() =>
            StatusCode(StatusCodes.Status501NotImplemented,
                new ApiResponse<object>("A agregação por categoria requer regras de negócio fora do CRUD básico."));

        [Authorize]
        [HttpGet("upcoming")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status501NotImplemented)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public IActionResult GetUpcoming() =>
            StatusCode(StatusCodes.Status501NotImplemented,
                new ApiResponse<object>("A seleção de movimentações futuras requer regras fora do CRUD básico."));
    }
}
