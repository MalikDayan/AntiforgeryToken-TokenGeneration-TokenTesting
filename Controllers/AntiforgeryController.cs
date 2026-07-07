using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace AntiforgeryDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AntiforgeryController : ControllerBase
    {
        private readonly IAntiforgery _antiforgery;

        public AntiforgeryController(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }
        [HttpGet("get-token")]
        public IActionResult GetToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

            return Ok(new
            {
                code = "200",
                message = "Token generated",
                data = new
                {
                    token = tokens.RequestToken
                }
            });
        }

        [HttpPost("verify-token")]
        public async Task<IActionResult> VerifyToken([FromHeader(Name = "X-XSRF-TOKEN")] string xsrfToken)
        {
            try
            {
                await _antiforgery.ValidateRequestAsync(HttpContext);

                return Ok(new
                {
                    code = "200",
                    message = "Token is valid"
                });
            }
            catch (AntiforgeryValidationException)
            {
                return BadRequest(new
                {
                    code = "400",
                    message = "Token is missing or invalid"
                });
            }
        }
    }
}