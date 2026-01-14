using ConductorSharp.Engine.Builders;
using ConductorSharp.Engine.Builders.Metadata;
using ConductorSharp.Engine.Model;
using Orders.Models;
using Orders.Workers;
using System.Numerics;

namespace Devices.Workflows
{
    public class InetProvisionInput : WorkflowInput<InetProvisionOutput>
    {
        public Guid OrderId { get; set; }

        public required string Hostname { get; set; }


        public required string Vendor { get; set; }


        public required string Customer { get; set; }


        public required string Name { get; set; }


        public int BandwidthUp { get; set; }


        public int BandwidthDown { get; set; }

        public required string Configuration { get; set; }
    }

    public class InetProvisionOutput : WorkflowOutput { }

    [OriginalName("INET_provision")]
    public class InetProvision : Workflow<InetProvision, InetProvisionInput, InetProvisionOutput>
    {
        GetOrderTask GetOrderTask{ get; set; }
        //InetConfigureDeviceV1 ConfigureDeviceV1 { get; set; }

        UpdateOrderTask UpdateOrderTask { get; set; }
        
        public InetProvision(WorkflowDefinitionBuilder<InetProvision, InetProvisionInput, InetProvisionOutput> builder) : base(builder)
        {
        }

        public override void BuildDefinition()
        {
            _builder.AddTask(a => a.GetOrderTask, wf => new GetOrderRequest
            {
                OrderId = wf.WorkflowInput.OrderId
            });

            /*_builder.AddTask(
                a => a.ConfigureDeviceV1,
                b=>new InetConfigureDeviceV1Input
                {
                    Hostname = b.WorkflowInput.Hostname
               }
                );*/

            _builder.AddTask(a => a.UpdateOrderTask, wf => new UpdateOrderRequest
            {
                OrderId = wf.WorkflowInput.OrderId,
                NewStatus = OrderState.InProgress
            });

            _builder.AddTask(a => a.UpdateOrderTask, wf => new UpdateOrderRequest
            {
                OrderId = wf.WorkflowInput.OrderId,
                NewStatus = OrderState.Completed
            });

        }
    }
}
