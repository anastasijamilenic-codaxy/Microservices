using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using Devices.Models;
using Devices.Repositories;
using MediatR;

namespace Devices.Workers
{
    public class GetLeastLoadedDeviceRequest : IRequest<GetLeastLoadedDeviceResponse>
    {

    }

    public class GetLeastLoadedDeviceResponse 
    {
        public Device Device { get; set; }


    }

    [OriginalName("DEVICES_get_least_loaded")]
    public class GGetLeastLoadedDeviceTask
   : SimpleTaskModel<GetLeastLoadedDeviceRequest, GetLeastLoadedDeviceResponse>
    {
    }

    [OriginalName("DEVICES_get_least_loaded")]
    public class GetLeastLoadedDeviceTask : TaskRequestHandler<GetLeastLoadedDeviceRequest, GetLeastLoadedDeviceResponse>
    {
        private readonly IDeviceRepository _repository;

        public GetLeastLoadedDeviceTask(IDeviceRepository repository)
        {
            _repository = repository;
        }
        public override Task<GetLeastLoadedDeviceResponse> Handle(GetLeastLoadedDeviceRequest request, CancellationToken cancellationToken)
        {
            var device = _repository.GetLeastLoaded();

            return Task.FromResult(
                new GetLeastLoadedDeviceResponse
                {
                    Device = device
                });
        }
    }
}
