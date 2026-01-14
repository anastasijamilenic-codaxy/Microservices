using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using Devices.Models;
using Devices.Repositories;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workers
{

    public class UpdateDeviceRequest : IRequest<UpdateDeviceResponse>
    {
        [Required]
        public string Hostname { get; set; }

        [RegularExpression(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$", ErrorMessage = "Invalid IP address")]

        public string? IpAddress { get; set; }
        public string? Model { get; set; }
        public DeviceType? Type { get; set; }
        public Vendor? Vendor { get; set; }

    }

    public class UpdateDeviceResponse
    {
        public Device Device { get; set; }
    }

    [OriginalName("DEVICES_update")]

    public class UpdateDeviceHandler : TaskRequestHandler<UpdateDeviceRequest, UpdateDeviceResponse>
    {
        private readonly IDeviceRepository _repository;

        public UpdateDeviceHandler(IDeviceRepository repository)
        {
            _repository = repository;
        }


        public override Task<UpdateDeviceResponse> Handle(UpdateDeviceRequest request, CancellationToken cancellationToken)
        {
            var deviceToUpdate = new Device
            {
                Hostname = request.Hostname,                     
                IpAddress = request.IpAddress ?? string.Empty,  
                Model = request.Model ?? string.Empty,          
                Type = request.Type ?? default,                
                Vendor = request.Vendor ?? default              
            };

            
            var updatedDevice = _repository.Update(deviceToUpdate);

            
            return Task.FromResult(new UpdateDeviceResponse { Device = updatedDevice });
        }
    }
}
