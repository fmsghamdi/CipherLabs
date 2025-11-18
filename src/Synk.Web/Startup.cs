using CL.ActiveEngine.AD.Jobs.Queues;
using CL.ActiveEngine.Core.Connectors;
using CL.ActiveEngine.Web.Services;
using CL.ActiveEngine.Workflow.ADSync.Services;
using CL.ActiveEngine.Core.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CL.ActiveEngine.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });
            services.AddActiveEngineContext(Configuration.GetConnectionString("DefaultConnection"));
            // Register SynkConfigDbContext for read-only sync jobs UI
            services.AddSynkConfigDb(Configuration.GetConnectionString("SynkConfigDb"));
            //services.AddActiveEngineContext<ActiveContext>(options =>
            //        options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
            //Load Modules of Active Engine 
            //var assembly = typeof(UsersController).GetTypeInfo().Assembly;
            //var part = new AssemblyPart(assembly);
            services.AddControllersWithViews().AddRazorRuntimeCompilation();


            //Adding httpclient
            services.AddHttpClient();
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<QueuedHostedService>();
            //Adding HttpClient
            services.AddHttpClient<ITaskService, TaskWriterService>();
            services.AddHttpClient<IApiReaderService, ApiReaderService>();
            services.AddScoped<IQueueService, TaskQueueService>();
            //.ConfigureApplicationPartManager(p =>
            //{
            //    p.ApplicationParts.Add(part);
            //    p.FeatureProviders.Add(new ViewComponentFeatureProvider());
            //})
            //;
            //Configure emdded resourse
            //services.Configure<RazorViewEngineOptions>(options =>
            //{
            //    options.FileProviders.Add(
            //              new EmbeddedFileProvider(typeof(UsersController).GetTypeInfo().Assembly));
            //});
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseEndpoints(endpoints =>
            {
                //routes.MapRoute(name: "areaRoute",
                //                template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                //routes.MapRoute("default"
                //    , "{controller=Home}/{Action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
            //app.UseMvc(routes =>
            //{
            //    routes.MapRoute(
            //        name: "areaRoute",
            //        template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            //    routes.MapRoute(
            //        name: "default",
            //        template: "{controller=Home}/{action=Index}/{id?}");
            //});
        }
    }
}
