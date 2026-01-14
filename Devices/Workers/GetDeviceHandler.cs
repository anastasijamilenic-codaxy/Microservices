using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using Devices.Models;
using Devices.Repositories;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workers
{
   
    public class GetDeviceRequest : IRequest<GetDeviceResponse>
    {
        [Required]
        public string Hostname { get; set; }
    }

    public class GetDeviceResponse
    {
        public Device Device { get; set; }

    }

    [OriginalName("DEVICES_get")]

    public class GetDeviceHandler : TaskRequestHandler<GetDeviceRequest, GetDeviceResponse>
    {
        private readonly IDeviceRepository _repository;

        public GetDeviceHandler(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public override Task<GetDeviceResponse> Handle(GetDeviceRequest request, CancellationToken cancellationToken)
        {
            var device = _repository.Get(request.Hostname);

            return Task.FromResult(
                new GetDeviceResponse
                {
                    Device = device
                });
        }
    }
}
