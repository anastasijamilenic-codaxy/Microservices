using MediatR;
using Microsoft.AspNetCore.Mvc;
using Orders.Workers;

namespace Orders.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get_all")]
        public async Task<ActionResult<GetAllOrdersResponse>> GetAll([FromQuery] GetAllOrdersRequest request)
        => Ok(await _mediator.Send(request));

        [HttpGet("get")]
        public async Task<ActionResult<GetOrderResponse>> Get([FromQuery] GetOrderRequest request)
            => Ok(await _mediator.Send(request));

        [HttpPost("create")]
        public async Task<ActionResult<CreateOrderResponse>> Create([FromBody] CreateOrderRequest request)
            => Ok(await _mediator.Send(request));

        [HttpPost("cancel")]
        public async Task<ActionResult<CancelOrderResponse>> Cancel([FromBody] CancelOrderRequest request)
            => Ok(await _mediator.Send(request));
    }
}
