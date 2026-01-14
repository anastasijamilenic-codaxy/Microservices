
    using ConductorSharp.Engine;
    using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using MediatR;
    using System.ComponentModel.DataAnnotations;

    namespace Devices.Workers
    {
        public class ApplyConfigurationRequest : IRequest<ApplyConfigurationResponse>
        {
            [Required]
            public string Hostname { get; set; }
            [Required]
            public string Configuration { get; set; } 
        }

        public class ApplyConfigurationResponse
        {
            public string Status { get; set; }

        }

    [OriginalName("DEVICES_apply_configuration")]
     public class ApplyConfigurationTask: SimpleTaskModel<ApplyConfigurationRequest, ApplyConfigurationResponse>
    {
    }


    [OriginalName("DEVICES_apply_configuration")]

        public class ApplyConfigurationHandler : TaskRequestHandler<ApplyConfigurationRequest, ApplyConfigurationResponse>
        {

            public override async Task<ApplyConfigurationResponse> Handle(ApplyConfigurationRequest request, CancellationToken cancellationToken)
            {
                var random = new Random();
                int delay = random.Next(15000, 20001);
                await Task.Delay(delay, cancellationToken);

                return new ApplyConfigurationResponse
                {
                    Status = "Configuration applied"
                };
            }
        }
    }


