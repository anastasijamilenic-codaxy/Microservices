using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using Orders.Models;
using Orders.Repositories;

namespace Orders.Workers
{
    public class CreateOrderRequest : IRequest<CreateOrderResponse>
    {
        public string Customer { get; set; }
        public string Hostname { get; set; }
        public ServiceCharacteristics Characteristics { get; set; } = new();
        public Guid? WorkflowId { get; set; }
    }

    public class CreateOrderResponse
    {
        public Order Order { get; set; } 
    }

    [OriginalName("ORDERING_create_order")]
    public class CreateOrderHandler : TaskRequestHandler<CreateOrderRequest, CreateOrderResponse>
    {
        private readonly IOrderRepository _repository;

        public CreateOrderHandler(IOrderRepository repository)
        {
            _repository = repository;
        }
        public override Task<CreateOrderResponse> Handle(CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var order = new Order
            {
                Customer = request.Customer,
                Hostname = request.Hostname,
                Characteristics = request.Characteristics,
                WorkflowId = request.WorkflowId
            };

            _repository.Create(order);
            return Task.FromResult(new CreateOrderResponse
            {
                Order = order
            });
        }
    }
}
