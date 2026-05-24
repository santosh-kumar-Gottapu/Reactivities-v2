
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace API.Controllers
{

    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>() ??throw new InvalidOperationException("Mediator service is unavailable");
    }
}