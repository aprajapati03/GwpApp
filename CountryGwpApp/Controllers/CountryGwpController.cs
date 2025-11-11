using Microsoft.AspNetCore.Mvc;
using CountryGwpApp.Services.Abstractions;
using CountryGwpService.Models;

namespace CountryGwpApp.Controllers
{
    [Route("server/api/gwp")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class CountryGwpController(IGwpService service) : ControllerBase
    {
        [HttpPost("avg")]
        public async Task<ActionResult<IDictionary<string, double>>> GetAverage([FromBody] CountryGwpRequest request)
        {
            var result = await service.GetAverageGwpAsync(request.Country, request.Lob);
            if (result == null || result.Count == 0)
                return NotFound();

            return Ok(result);
        }
    }
}
