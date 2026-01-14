using ConductorSharp.Engine.Builders;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using ConductorSharp.Toolkit.Tasks;
using Devices.Workers;
using System.ComponentModel.DataAnnotations;

namespace Devices.Workflows
{
    public class InetPrecheckInput : WorkflowInput<InetPrecheckOutput>
    {
        [Required]
        public string Customer{ get; set; }
        [Required]
        public string Username { get; set; }

        [Required]
        public string Hostname { get; set; }

        [Required]
        public string Name { get; set; }

        public int BandwidthUp { get; set; }
        public int BandwidthDown { get; set; }
    }

    public class InetPrecheckOutput : WorkflowOutput { }

    [OriginalName("INET_precheck")]
    [WorkflowMetadata(OwnerEmail = "test@test.com")]
    public class InetPrecheck : Workflow<InetPrecheck, InetPrecheckInput, InetPrecheckOutput>
    {
        UsersGet UsersGet { get; set; }
        ValidateCharacteristicsTask ValidateCharacteristicsTask { get; set; }
        public InetPrecheck(WorkflowDefinitionBuilder<InetPrecheck, InetPrecheckInput, InetPrecheckOutput> builder) : base(builder)
        {
        }

        public override void BuildDefinition()
        {
            _builder.AddTask(a => a.UsersGet, wf => new UsersGetInput
            {
                Username = wf.Input.Username
            });

            
            _builder.AddTask(a => a.ValidateCharacteristicsTask, wf => new ValidateCharacteristicsRequest
            {
                Customer = wf.WorkflowInput.Customer,
                Hostname = wf.WorkflowInput.Hostname,
                Name = wf.WorkflowInput.Name,
                BandwidthUp = wf.WorkflowInput.BandwidthUp,
                BandwidthDown = wf.WorkflowInput.BandwidthDown
            });
        }
    }
}
