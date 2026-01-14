using ConductorSharp.Engine.Extensions;
using ConductorSharp.Engine.Health;
using Users.Repositories;
using Users.Workers;

namespace Users.Extensions
{

    public static class ServiceCollectionExtension
    {
        public static IServiceCollection ConfigureApiEnabled(this IServiceCollection hostBuilder, ConfigurationManager configuration)
        {
            hostBuilder.AddSingleton<IUserRepository, PostgresUserRepository>();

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

            hostBuilder.RegisterWorkerTask<GetAllUsersHandler>();
            hostBuilder.RegisterWorkerTask<GetUserHandler>();
            hostBuilder.RegisterWorkerTask<CreateUserHandler>();
            hostBuilder.RegisterWorkerTask<DeleteUserHandler>();
            hostBuilder.RegisterWorkerTask<UpdateUserHandler>();
           

            return hostBuilder;

            

        }
    }
}


