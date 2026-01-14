using ConductorSharp.Engine.Builders;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using Devices.Models;
using Devices.Workers;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workflows
{
    public class InetConfigureDeviceInput : WorkflowInput<InetConfigureDeviceOutput>
    {
       

        public required string Hostname { get; set; }

       
        public Vendor Vendor { get; set; }

     
        public required string Customer { get; set; }

       
        public required string Name { get; set; }

        
        public int BandwidthUp { get; set; }

        
        public int BandwidthDown { get; set; }
       
        public required string Configuration { get; set; }
    }

    public class InetConfigureDeviceOutput : WorkflowOutput { }

    [OriginalName("INET_configure_device")]
    [WorkflowMetadata(OwnerEmail = "owner@abc.com")]
   
    public class InetConfigureDevice : Workflow<InetConfigureDevice, InetConfigureDeviceInput, InetConfigureDeviceOutput>
    {
        GetLeastLoadedDeviceTask GetLeastLoadedDeviceTask { get; set; }
        GenerateConfigurationTask GenerateConfigurationTask{ get; set; }
        ApplyConfigurationTask ApplyConfigurationTask { get; set; }
        public InetConfigureDevice(WorkflowDefinitionBuilder<InetConfigureDevice, InetConfigureDeviceInput, InetConfigureDeviceOutput> builder) : base(builder)
        {
        }

        public override void BuildDefinition()
        {
            _builder.AddTask(a => a.GetLeastLoadedDeviceTask, wf => new GetLeastLoadedDeviceRequest
            {

            });

            

            _builder.AddTask(a => a.GenerateConfigurationTask, wf => new GenerateConfigurationRequest
            {
                Hostname = wf.WorkflowInput.Hostname,
                Vendor = wf.WorkflowInput.Vendor,
                Customer = wf.WorkflowInput.Customer,
                Name = wf.WorkflowInput.Name,
                BandwidthUp = wf.WorkflowInput.BandwidthUp,
                BandwidthDown = wf.WorkflowInput.BandwidthDown

            });

            _builder.AddTask(a => a.ApplyConfigurationTask, wf => new ApplyConfigurationRequest
            {
                Hostname = wf.WorkflowInput.Hostname,
                Configuration = wf.WorkflowInput.Configuration

            });


        }
    }
}
