using ConductorSharp.Engine.Extensions;
using ConductorSharp.Engine.Health;
using Devices.Repositories;
using Devices.Workers;
using Devices.Workflows;


namespace Devices.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection ConfigureApiEnabled(this IServiceCollection hostBuilder, ConfigurationManager configuration)
        {
            hostBuilder.AddScoped<IDeviceRepository, PostgresDeviceRepository>();
            //hostBuilder.AddScoped<IDeviceRepository, InMemoryRepository>();

          hostBuilder
                .AddConductorSharp(baseUrl: configuration.GetValue<string>("Conductor:BaseUrl"))
                .AddAlternateClient(baseUrl: configuration.GetValue<string>("Conductor:AlternateUrl"), "Alternate", "api/workflow", true)
                .AddExecutionManager(
                    maxConcurrentWorkers: configuration.GetValue<int>("Conductor:MaxConcurrentWorkers"),
                    sleepInterval: configuration.GetValue<int>("Conductor:SleepInterval"),
                    longPollInterval: configuration.GetValue<int>("Conductor:LongPollInterval"),
                    domain: configuration.GetValue<string>("Conductor:WorkerDomain"),
                    typeof(ServiceCollectionExtensions).Assembly
                )
                .SetHealthCheckService<FileHealthService>()
                .AddPipelines(pipelines =>
                {
                    pipelines.AddExecutionTaskTracking();
                    pipelines.AddContextLogging();
                    pipelines.AddRequestResponseLogging();
                    pipelines.AddValidation();
                });


          

            hostBuilder.RegisterWorkerTask<GetAllDevicesHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<GetDeviceHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<GetLeastLoadedDeviceTask>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<CreateDeviceHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<UpdateDeviceHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<ApplyConfigurationHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<DeleteDeviceHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<ValidateCharacteristicsHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });
            hostBuilder.RegisterWorkerTask<GenerateConfigurationHandler>(opt =>
            {
                opt.OwnerEmail = "owneremail@gmail.com";
            });

            hostBuilder.RegisterWorkflow<InetPrecheck>();
            hostBuilder.RegisterWorkflow<InetConfigureDevice>();

           






            return hostBuilder;
        }

    }
}
