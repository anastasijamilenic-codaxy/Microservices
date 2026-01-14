using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using Orders.Models;
using Orders.Repositories;

namespace Orders.Workers
{
    public class CancelOrderRequest : IRequest<CancelOrderResponse>
    {
        public Guid OrderId { get; set; }
    }

    public class CancelOrderResponse
    {
        public Order Order { get; set; } 
    }

    [OriginalName("ORDERING_cancel_order")]

    public class CancelOrderHandler : TaskRequestHandler<CancelOrderRequest, CancelOrderResponse>
    {
        private readonly IOrderRepository _repository;

        public CancelOrderHandler(IOrderRepository repository)
        {
            _repository = repository;
        }
        public override Task<CancelOrderResponse> Handle(CancelOrderRequest request, CancellationToken cancellationToken)
        {
            var order = _repository.Cancel(request.OrderId);
            return Task.FromResult(new CancelOrderResponse { Order = order });
        }
    }
}
