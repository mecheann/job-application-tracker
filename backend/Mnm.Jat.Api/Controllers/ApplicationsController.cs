using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mnm.Jat.Application.Features.Applications.Queries.GetApplications;

namespace Mnm.Jat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly IMediator mediator;

        public ApplicationsController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("getuserapplications")]
        public async Task<IActionResult> GetUserApplications(Guid userId)
        {
            var result = await mediator.Send(new GetApplicationsQuery(userId));
            return Ok(result);
        }
    }
}
