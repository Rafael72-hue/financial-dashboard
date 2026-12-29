using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class FinancialAccountController : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetAll()
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Create([FromBody] FinancialAccount account)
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
        public IActionResult Update(int id, [FromBody] FinancialAccount account)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Deactivate(int id)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }
    }
}
