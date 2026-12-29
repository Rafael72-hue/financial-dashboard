using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        [HttpGet("summary")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetSummary(
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpGet("cash-flow")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetCashFlow(
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpGet("expenses-by-category")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetExpensesByCategory(
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpGet("upcoming")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetUpcoming()
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }
    }
}
