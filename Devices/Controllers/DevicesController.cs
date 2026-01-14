using Devices.Workers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Devices.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DevicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get_all")]
        public async Task<ActionResult<GetAllDevicesResponse>> GetAll([FromQuery] GetAllDevicesRequest request)
            => Ok(await _mediator.Send(request));

        [HttpGet("get")]
        public async Task<ActionResult<GetDeviceResponse>> Get([FromQuery] GetDeviceRequest request)
            => Ok(await _mediator.Send(request));

        [HttpPost("create")]
        public async Task<ActionResult<CreateDeviceResponse>> Create([FromBody] CreateDeviceRequest request)
       => Ok(await _mediator.Send(request));

        [HttpPut("update")]
        public async Task<ActionResult<UpdateDeviceResponse>> Update([FromBody] UpdateDeviceRequest request)
            => Ok(await _mediator.Send(request));

        [HttpDelete("delete")]
        public async Task<ActionResult<DeleteDeviceResponse>> Delete([FromQuery] DeleteDeviceRequest request)
            => Ok(await _mediator.Send(request));
    }
}
