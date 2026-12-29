using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/transfers")]
    [ApiController]
    public class TransfersController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult Create([FromBody] Transfer transfer)
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public IActionResult GetAll()
        {
            return StatusCode(StatusCodes.Status501NotImplemented);
        }
    }
}
