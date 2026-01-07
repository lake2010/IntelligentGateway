using IntelligentGateway.Extension;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Platform;
using IntelligentGateway.Services;
using IntelligentGateway.SmartCommunity.Server;
using IntelligentGateway.SmartCommunity.TaskJob;
using IntelligentGateway.SmartCommunity.WebSockets;
using IntelligentGateway.Tools;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace IntelligentGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddSingleton(new AppSettingsTools(builder.Environment.ContentRootPath));
            builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
            var configBuilder = new ConfigurationBuilder();
            IConfiguration configuration = configBuilder.AddJsonFile("projectsettings.json", false, true).Build();
            configuration.Bind("TPWebSocketServer", GlobalVariables.TPWebSocketServerSetting);
            configuration.Bind("IGWebSocketServer", GlobalVariables.IGWebSocketServerSetting);
            configuration.Bind("IGSerialPort", GlobalVariables.IGSerialPortSetting);
            configuration.Bind("SMLIGSerialPort", GlobalVariables.SMLIGSerialPortSetting);
            configuration.Bind("IGTCPServer", GlobalVariables.IGTCPServerSetting);
            configuration.Bind("SignPoint", GlobalVariables.SignalPointSetting);
            configuration.Bind("DebugWebSocketServer", GlobalVariables.DebugWebSocketServerSetting);
            var jwtSettings = new JwtSettings();
            builder.Configuration.Bind("JwtSettings", jwtSettings);
            SyncPanelInfo syncInfo = new SyncPanelInfo();
            builder.Configuration.Bind("SyncPanelInfo", syncInfo);
            GlobalVariables.SyncPanelUser = syncInfo.SyncUser;
            GlobalVariables.SyncPanelPassword = syncInfo.SyncPassword;
            if (builder.Configuration["DefineOpenDoorTime"] == null)
                GlobalVariables.DefineOpenDoorTime = 4;
            else GlobalVariables.DefineOpenDoorTime = byte.Parse(builder.Configuration["DefineOpenDoorTime"].ToString());
            if (builder.Configuration["DefineCloseDoorTime"] == null)
                GlobalVariables.DefineCloseDoorTime = 4;
            else GlobalVariables.DefineCloseDoorTime = byte.Parse(builder.Configuration["DefineCloseDoorTime"].ToString());
            if (builder.Configuration["UseMqttCA"] == null)
                GlobalVariables.UseMqttCA = 0;
            else GlobalVariables.UseMqttCA = int.Parse(builder.Configuration["UseMqttCA"].ToString());
            if (builder.Configuration["RoomId"] == null)
                GlobalVariables.RoomId = "01";
            else GlobalVariables.RoomId = builder.Configuration["RoomId"].ToString();
            if (builder.Configuration["OutWaitTime"] == null)
                GlobalVariables.OutWaitTime = 0;
            else GlobalVariables.OutWaitTime = int.Parse(builder.Configuration["OutWaitTime"].ToString());
            if (builder.Configuration["BuildId"] == null)
                GlobalVariables.BuildId = "01";
            else GlobalVariables.BuildId = builder.Configuration["BuildId"].ToString();
            if (builder.Configuration["UnitId"] == null)
                GlobalVariables.UnitId = "01";
            else GlobalVariables.UnitId = builder.Configuration["UnitId"].ToString();
            if (builder.Configuration["CheckBuild"] == null)
                GlobalVariables.CheckBuild = 0;
            else GlobalVariables.CheckBuild = int.Parse(builder.Configuration["CheckBuild"].ToString());
            if (builder.Configuration["SerialDebugPortName"] == null)
                GlobalVariables.DebugSerialWebSocketServerSetting.PortName = "";
            else GlobalVariables.DebugSerialWebSocketServerSetting.PortName = builder.Configuration["SerialDebugPortName"].ToString();
            if (builder.Configuration["SerialDebugIPAddress"] == null)
                GlobalVariables.DebugSerialWebSocketServerSetting.IPAddress = "";
            else GlobalVariables.DebugSerialWebSocketServerSetting.IPAddress = builder.Configuration["SerialDebugIPAddress"].ToString();
            if (builder.Configuration["SerialDebugPort"] == null)
                GlobalVariables.DebugSerialWebSocketServerSetting.Port = "";
            else GlobalVariables.DebugSerialWebSocketServerSetting.Port = builder.Configuration["SerialDebugPort"].ToString();
            //GlobalVariables.DebugSerialWebSocketServerSetting.Port = .Configuration["SerialPortDebug:Port"].ToString();
            //GlobalVariables.DebugSerialWebSocketServerSetting.PortName = "";
            //GlobalVariables.DebugSerialWebSocketServerSetting.IPAddress = "";

            //IConfiguration configuration2 = configBuilder.AddJsonFile("appsettings.json", false, true).Build();
            //configuration2.Bind("MqttConfig", GlobalVariables.MqttConfigInfoSetting);
            //configuration2.Bind("DSFIGSerialPort", GlobalVariables.DSFIGSerialPortSetting);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(options =>
               {
                   options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidateAudience = true,
                       ValidateLifetime = true,
                       ValidateIssuerSigningKey = true,
                       ValidAudience = jwtSettings.Audience,
                       ValidIssuer = jwtSettings.Issuer,
                       IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
                   };
               });

            builder.Services.AddControllers(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                //options.JsonSerializerOptions.PropertyNamingPolicy = null;
                //options.JsonSerializerOptions.ReferenceLoopHandling = ReferenceLoopHandling.Serialize;               
                options.JsonSerializerOptions.Converters.Add(new IntelligentGateway.Extension.DateTimeConverter());
            });
            builder.Services.AddControllers();
            builder.Services.AddControllersWithViews();

            //定时删除日志
            //ServiceWorkTask.Work();

            //builder.Services.AddSingleton<DeviceServer>();

            builder.Services.AddMvc();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            var app = builder.Build();
            //app.Urls.Add("http://192.168.1.240:7167");
            // Configure the HTTP request pipeline.text / plain

            app.UseStaticFiles();
            app.UseStaticFiles(new StaticFileOptions
            {
                ContentTypeProvider = new FileExtensionContentTypeProvider(new Dictionary<string, string>
                {
                    {".log","text/plain" }
                }),
                FileProvider = new PhysicalFileProvider(
                        Path.Combine(builder.Environment.ContentRootPath, "logs")),
                RequestPath = "/logs"

            });
            // app.UseHttpsRedirection();
            app.UseRouting();

            //app.UseWebSockets();
            //app.UseMiddleware<ElevatorWebSocketMiddleware>();

            app.UseAuthentication();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(name: "default",
                pattern: "{controller=Login}/{action=Index}/{id?}");

            });
            if (!CommServices.GetDeviceList())
            {
                Log.Debug("没有可用的设备数据!");
            }
            if (!CommServices.SignalPointList())
            {
                Log.Debug("没有可用的点位信息!");
            }
            //app.UseIGWebSocketClient();
            //app.UseTPWebSocketServer();
            app.UseSerialPort();
            //app.UseIGTCPServer();
            //app.UseMqttClient();
            //app.UseCheckHearBeat();
            //app.UseTaskRun();
            //app.UseDeviceServer();
            app.UseCheckLog();
            //app.StartSignalPoint();
            app.Run();
        }
    }
}
