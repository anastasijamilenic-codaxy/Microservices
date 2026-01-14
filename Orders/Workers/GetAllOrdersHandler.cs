using ConductorSharp.Client;
using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Orders.Models;
using Orders.Repositories;

namespace Orders.Workers
{
    public class GetAllOrdersRequest : IRequest<GetAllOrdersResponse>
    {
        public string? Customer { get; set; }
        public string? ServiceName { get; set; }
    }

    public class GetAllOrdersResponse
    {
        public List<Order> Orders { get; set; } = new();
    }

    [OriginalName("ORDERING_get_all")]

    public class GetAllOrdersHandler : TaskRequestHandler<GetAllOrdersRequest, GetAllOrdersResponse>
    {
        private readonly IOrderRepository _repository;

        public GetAllOrdersHandler(IOrderRepository repository)
        {
            _repository = repository;
        }


        public override Task<GetAllOrdersResponse> Handle(GetAllOrdersRequest request, CancellationToken cancellationToken)
        {
            var orders = _repository.GetAll(request.Customer, request.ServiceName).ToList();
            return Task.FromResult(
                new GetAllOrdersResponse
                {
                    Orders = orders
                });
        }
    }
}
