using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using MediatR;
using Orders.Models;
using Orders.Repositories;

namespace Orders.Workers
{
    public class GetOrderRequest : IRequest<GetOrderResponse>
    {
        public Guid OrderId { get; set; }
    }

    public class GetOrderResponse
    {
        public Order? Order { get; set; }
    }

    [OriginalName("ORDERING_get")]
    public class GetOrderTask
  : SimpleTaskModel<GetOrderRequest, GetOrderResponse>
    {
    }


    [OriginalName("ORDERING_get")]

    public class GetOrderHandler : TaskRequestHandler<GetOrderRequest, GetOrderResponse>
    {
        private readonly IOrderRepository _repository;

        public GetOrderHandler(IOrderRepository repository)
        {
            _repository = repository;
        }
        public override Task<GetOrderResponse> Handle(GetOrderRequest request, CancellationToken cancellationToken)
        {
            var order = _repository.Get(request.OrderId) ?? throw new InvalidOperationException("Order not found"); ;
            return Task.FromResult(new GetOrderResponse{
                Order = order
            });
        }
    }
}
