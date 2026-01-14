using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using Devices.Models;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workers
{
    public class GenerateConfigurationRequest : IRequest<GenerateConfigurationResponse>
    {
        [Required]
        public string Hostname { get; set; }

        [Required]
        public Vendor Vendor { get; set; }

        [Required]
        public string Customer { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(1, int.MaxValue)]
        public int BandwidthUp { get; set; }

        [Range(1, int.MaxValue)]
        public int BandwidthDown { get; set; }
    }

    public class GenerateConfigurationResponse
    {
        public string Configuration { get; set; }

    }
    [OriginalName("DEVICES_generate_configuration")]
    public class GenerateConfigurationTask
   : SimpleTaskModel<GenerateConfigurationRequest, GenerateConfigurationResponse>
    {
    }

    [OriginalName("DEVICES_generate_configuration")]

    public class GenerateConfigurationHandler : TaskRequestHandler<GenerateConfigurationRequest, GenerateConfigurationResponse>
    {
        private readonly string _templateFolder = Path.Combine(AppContext.BaseDirectory, "Templates");

        public override Task<GenerateConfigurationResponse> Handle(GenerateConfigurationRequest request, CancellationToken cancellationToken)
        {
            var template = LoadTemplate(request.Vendor);

            var configuration = template
                .Replace("{{product}}", request.Name)
                .Replace("{{customer}}", request.Customer)
                .Replace("{{bandwidth_up}}", request.BandwidthUp.ToString())
                .Replace("{{bandwidth_down}}", request.BandwidthDown.ToString());

            return Task.FromResult(new GenerateConfigurationResponse
            {
                Configuration = configuration
            });
        }

        private string LoadTemplate(Vendor vendor)
        {
            string fileName = vendor switch
            {
                Vendor.Jupiter => "jupiter.txt",
                Vendor.Mars => "mars.txt",
                _ => throw new InvalidOperationException($"Unsupported vendor: {vendor}")
            };

            string path = Path.Combine(_templateFolder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Template file not found: {path}");

            return File.ReadAllText(path);
        }
    }
}