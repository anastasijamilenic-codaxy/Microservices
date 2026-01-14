using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using Devices.Models;
using Devices.Repositories;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workers
{
    
    public class GetAllDevicesRequest : IRequest<GetAllDevicesResponse>
    {
        [RegularExpression(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "Invalid IP address")]

        public string? IpAddress { get; set; }
        public Vendor? Vendor { get; set; }
    }

    public class GetAllDevicesResponse
    {
        public List<Device> Devices { get; set; } = new();
    }


    [OriginalName("DEVICES_get_all")]
    public class GetAllDevicesHandler : TaskRequestHandler<GetAllDevicesRequest, GetAllDevicesResponse>
    {
        private readonly IDeviceRepository _repository;

        public GetAllDevicesHandler(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public override Task<GetAllDevicesResponse> Handle(GetAllDevicesRequest request, CancellationToken cancellationToken)
        {
            var devices = _repository.GetAll(request.IpAddress, request.Vendor).ToList();

            return Task.FromResult(
                new GetAllDevicesResponse
                {
                    Devices = devices
                });
        }
    }
}
