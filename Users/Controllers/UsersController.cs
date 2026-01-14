using MediatR;
using Microsoft.AspNetCore.Mvc;
using Users.Workers;

namespace Users.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get_all")]
        public async Task<ActionResult<GetAllUsersResponse>> GetAll([FromQuery] GetAllUsersRequest request)
        => Ok(await _mediator.Send(request));

        [HttpGet("get")]
        public async Task<ActionResult<GetUserResponse>> Get([FromQuery] GetUserRequest request)
            => Ok(await _mediator.Send(request));

        [HttpPost("create")]
        public async Task<ActionResult<CreateUserResponse>> Create([FromBody] CreateUserRequest request)
            => Ok(await _mediator.Send(request));

        [HttpPut("update")]
        public async Task<ActionResult<UpdateUserResponse>> Update([FromBody] UpdateUserRequest request)
            => Ok(await _mediator.Send(request));

        [HttpDelete("delete")]
        public async Task<ActionResult<DeleteUserResponse>> Delete([FromQuery] DeleteUserRequest request)
            => Ok(await _mediator.Send(request));
    }
}
