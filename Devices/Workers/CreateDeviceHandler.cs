using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using Devices.Models;
using Devices.Repositories;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workers
{

    public class CreateDeviceRequest : IRequest<CreateDeviceResponse>
    {
        [Required]
        [RegularExpression(@"^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$", ErrorMessage = "Invalid MAC address")]
        public string Mac { get; set; }
        [Required]
        public string Hostname { get; set; }
        [Required]
        [RegularExpression(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "Invalid IP address")]

        public string IpAddress { get; set; }
        [Required]
        public DeviceType Type { get; set; }
        [Required]
        public Vendor Vendor { get; set; }
        [Required]
        public string Model { get; set; } 
    }

    public class CreateDeviceResponse
    {
        public Device Device { get; set; } 


    }

    [OriginalName("DEVICES_create")]
    public class CreateDeviceHandler : TaskRequestHandler<CreateDeviceRequest, CreateDeviceResponse>
    {
        private readonly IDeviceRepository _repository;

        public CreateDeviceHandler(IDeviceRepository repository)
        {
            _repository = repository;
        }
        public override Task<CreateDeviceResponse> Handle(CreateDeviceRequest request, CancellationToken cancellationToken)
        {
            var device = new Device
            {
                Mac = request.Mac,
                Hostname = request.Hostname,
                IpAddress = request.IpAddress,
                Type = request.Type,
                Vendor = request.Vendor,
                Model = request.Model
            };

            _repository.Add(device);

            return Task.FromResult(new CreateDeviceResponse { Device = device });
        }
    }
    
}
