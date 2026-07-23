using MediatR;
using Microsoft.AspNetCore.Mvc;
using Mnm.Jat.Application.Features.Auth.Commands.SignIn;
using Mnm.Jat.Application.Features.Auth.Commands.SignUp;
using Mnm.Jat.Infrastructure.Authentication;

namespace Mnm.Jat.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator mediator;
        private readonly AuthCookieOptions authCookieOptions;
        public AuthController(IMediator mediator, Microsoft.Extensions.Options.IOptions<AuthCookieOptions> authCookieOptions)
        {
            this.mediator = mediator;
            this.authCookieOptions = authCookieOptions.Value;
        }


        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] SignUpCommand command)
        {
            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] SignInCommand command)
        {
            var result = await mediator.Send(command);

            var token = result.Token;

            Response.Cookies.Append(authCookieOptions.Name, token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(authCookieOptions.ExpiryDays)
            });

            return NoContent();
        }
    }
}
