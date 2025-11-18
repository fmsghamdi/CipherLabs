using CL.ActiveEngine.AD.Jobs.HostedServices;
using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Core.Data;
using CL.ActiveEngine.Workflow.ADSync;
using CL.ActiveEngine.Workflow.ADSync.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Synk.Identity.Management.Automation;

namespace CL.ActiveEngine.AD.Jobs
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public IConfiguration Configuration { get; }
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {

            //services.AddHostedService<DeprovisionUserHostedService>();
            //Adding User Hosted services
            // Disabled legacy AD sync for this SQL-only demo run
            // services.AddHostedService<ProvisionHostedService>();

            // Register the demo sync job that runs once and then exits
            services.AddHostedService<HostedServices.SyncOnceHostedService>();
            //////Adding Queue Receiver Hosted Service
            //services.AddHostedService<AsynchronousHostedService>();
            ////////Adding Queue Hosted service
            //services.AddHostedService<QueuedHostedService>();
            ////Adding Singelton Queue
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            //services.AddHostedService<TimersHostedService>();
            services.AddActiveEngineContext(Configuration.GetConnectionString("DefaultConnection"));

            // New SQL Server contexts for demo sync (non-breaking registrations)
            services.AddUniversitySourceDb(Configuration.GetConnectionString("UniversitySourceDb"));
            services.AddSynkConfigDb(Configuration.GetConnectionString("SynkConfigDb"));

            // Sync runner
            services.AddScoped<Services.ISyncRunner, Services.SyncRunner>();
            //Adding HttpClient
            services.AddHttpClient<ITaskService, TaskWriterService>();
            services.AddHttpClient<IApiReaderService, ApiReaderService>();
            services.AddScoped<IQueueService, TaskQueueService>();
            services.AddScoped(typeof(UserProvisioning));
            //Add Context to read the data
            //services.AddActiveEngineContext    
            //services.AddActiveEngineContext(Configuration.GetConnectionString("DefaultConnection"));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
           
        }
    }
}
