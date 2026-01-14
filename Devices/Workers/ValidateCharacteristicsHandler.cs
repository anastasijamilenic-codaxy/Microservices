using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using MediatR;
using System.ComponentModel.DataAnnotations;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Devices.Workers
{
    public class ValidateCharacteristicsRequest : IRequest<ValidateCharacteristicsResponse>
    {
        [Required]
        public string Customer { get; set; } 

        [Required]
        public string Hostname { get; set; } 

        [Required]
        public string Name { get; set; } 

        public int BandwidthUp { get; set; }
        public int BandwidthDown { get; set; }
    }

    public class ValidateCharacteristicsResponse
    {
        public bool IsValid { get; set; }

    }
    [OriginalName("DEVICES_validate_characteristics")]
    public class ValidateCharacteristicsTask
   : SimpleTaskModel<ValidateCharacteristicsRequest, ValidateCharacteristicsResponse>
    {
    }

    [OriginalName("DEVICES_validate_characteristics")]

    public class ValidateCharacteristicsHandler : TaskRequestHandler<ValidateCharacteristicsRequest, ValidateCharacteristicsResponse>
    {
        private readonly string _folder = Path.Combine(AppContext.BaseDirectory, "Schemas");
        public override Task<ValidateCharacteristicsResponse> Handle(ValidateCharacteristicsRequest request, CancellationToken cancellationToken)
        {
                string schemaFile = Path.Combine(_folder, $"{request.Name}.yaml");
                if (!File.Exists(schemaFile))
                    throw new FileNotFoundException($"Schema file not found for service {request.Name}");

                var deserializer = new DeserializerBuilder()
                   .WithNamingConvention(CamelCaseNamingConvention.Instance)
                   .Build();

                var schema = deserializer.Deserialize<ServiceSchema>(File.ReadAllText(schemaFile));

                if (!schema.BandwidthUp.Contains(request.BandwidthUp))
                    throw new InvalidOperationException($"BandwidthUp value {request.BandwidthUp} is not allowed. Allowed: {string.Join(", ", schema.BandwidthUp)}");


                if (!schema.BandwidthDown.Contains(request.BandwidthDown))
                    throw new InvalidOperationException($"BandwidthDown value {request.BandwidthDown} is not allowed. Allowed: {string.Join(", ", schema.BandwidthDown)}");

                return Task.FromResult(new ValidateCharacteristicsResponse
                {
                    IsValid = true
                });

        }

        private class ServiceSchema
        {
            public string Name { get; set; }
            public List<int> BandwidthUp { get; set; } = new();
            public List<int> BandwidthDown { get; set; } = new();
        }

    }
}
