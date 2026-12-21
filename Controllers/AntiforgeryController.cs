using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SalesAPI.Controllers
{
    [ApiController]
    [Route("api/antiforgery")]
    public class AntiforgeryController : ControllerBase
    {
        private readonly IAntiforgery _antiforgery;

        public AntiforgeryController(
            IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        [Authorize]
        [HttpGet("token")]
        public IActionResult GetToken()
        {
            var tokens =
                _antiforgery.GetAndStoreTokens(HttpContext);

            Response.Headers.CacheControl = "no-store";

            return Ok(new
            {
                requestToken = tokens.RequestToken
            });
        }
    }
}