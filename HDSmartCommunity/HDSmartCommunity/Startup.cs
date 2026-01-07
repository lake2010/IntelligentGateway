using HDSmartCommunity.BUS.MqttBUS;
using HDSmartCommunity.Models;
using HDSmartCommunity.Serial;
using HDSmartCommunity.WebSockets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            CommVars.Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSession(options =>
            {
                // 设置 Session 过期时间
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
            });
            services.AddControllersWithViews();

            //定时删除日志
            ServiceWorkTask.Work();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<SerialServer>();
            //services.AddSingleton<IMqttDevices, MqttDevices>();
            //services.AddSingleton<FXMqttClient>();
            services.AddRazorPages().AddRazorRuntimeCompilation();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //ServicesLocator.Instance = app.ApplicationServices;
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
           /* else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }*/
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSession();
            app.UseRouting();
            // 跨域解决
            app.UseCors(options =>
            {
                options.WithOrigins("http://localhost:8080", "http://localhost:8081");
                options.AllowAnyHeader();
                options.AllowAnyMethod();
                //options.AllowAnyOrigin(); 
                options.AllowCredentials();
            });

            app.UseWebSockets();
            app.UseMiddleware<ElevatorWebSocketMiddleware>();

            app.UseAuthorization();
            app.UseSerialServer();
            //app.UseMqttClient();


            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=ViewLogin}/{action=Index}/{id?}");
            });
        }

        public class ServicesLocator
        {
            public static IServiceProvider Instance { get; set; }

        }
    }
}
