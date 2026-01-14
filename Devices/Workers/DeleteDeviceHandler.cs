using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using Devices.Repositories;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workers
{
    public class DeleteDeviceRequest : IRequest<DeleteDeviceResponse>
    {
        [Required]
        public string Hostname { get; set; } 

    }

    public class DeleteDeviceResponse
    {
        public bool IsDeleted { get; set; } = false;

    }

    [OriginalName("DEVICES_delete")]

    public class DeleteDeviceHandler : TaskRequestHandler<DeleteDeviceRequest, DeleteDeviceResponse>
    {
        private readonly IDeviceRepository _repository;

        public DeleteDeviceHandler(IDeviceRepository repository)
        {
            _repository = repository;
        }
        public override Task<DeleteDeviceResponse> Handle(DeleteDeviceRequest request, CancellationToken cancellationToken)
        {
            _repository.Delete(request.Hostname);


            return Task.FromResult(new DeleteDeviceResponse{ IsDeleted = true });

        }
    }
}
