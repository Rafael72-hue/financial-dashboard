using backend.Enums;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/transactions")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetAll(
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to,
            [FromQuery] int? accountId,
            [FromQuery] int? categoryId,
            [FromQuery] TransactionType? type,
            [FromQuery] TransactionStatus? status,
            [FromQuery] int? page,
            [FromQuery] int? pageSize)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Create([FromBody] Transaction transaction)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetById(int id)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Update(int id, [FromBody] Transaction transaction)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult CancelOrDelete(int id)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }
    }
}
