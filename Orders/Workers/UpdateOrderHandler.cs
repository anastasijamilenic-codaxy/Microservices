using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using MediatR;
using Orders.Models;
using Orders.Repositories;

namespace Orders.Workers
{
    
    public class UpdateOrderRequest : IRequest<UpdateOrderResponse>
    {
        public Guid OrderId { get; set; }
        public OrderState NewStatus { get; set; } 
    }

   
    public class UpdateOrderResponse
    {
        public bool Success { get; set; }
    }

    [OriginalName("ORDERS_update")]
    public class UpdateOrderTask
        : SimpleTaskModel<UpdateOrderRequest, UpdateOrderResponse>
    {
    }

    
    [OriginalName("ORDERS_update")]
    public class UpdateOrderHandler : TaskRequestHandler<UpdateOrderRequest, UpdateOrderResponse>
    {
        private readonly IOrderRepository _repository;

        public UpdateOrderHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public override Task<UpdateOrderResponse> Handle(UpdateOrderRequest request, CancellationToken cancellationToken)
        {
            var order = _repository.Get(request.OrderId)
                        ?? throw new InvalidOperationException($"Order {request.OrderId} not found");

            order.State = request.NewStatus;
            _repository.Update(order);

            return Task.FromResult(new UpdateOrderResponse
            {
                Success = true
            });
        }
    }
}
