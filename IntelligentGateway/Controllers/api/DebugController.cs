using IntelligentGateway.Model;
using IntelligentGateway.Services;
using IntelligentGateway.SmartCommunity.BUS;
using IntelligentGateway.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebugController : ControllerBase
    {
        [HttpPost]
        [Route("StartDebug")]
        public ResponseMessage StartDebug()
        {
            ResponseMessage message = new ResponseMessage();
            DebugServices debugServices = new DebugServices();
            message = debugServices.StartDebug();
            return message;
        }
        [HttpPost]
        [Route("StopDebug")]
        public ResponseMessage StopDebug()
        {
            ResponseMessage message = new ResponseMessage();
            DebugServices debugServices = new DebugServices();
            message = debugServices.StoptDebug();
            return message;
        }

        [HttpPost]
        [Route("QuerySerialDebug")]
        public ResponseMessage QuerySerialDebug()
        {

            ResponseMessage message = new ResponseMessage();
            try
            {
                SerialDebug serialDebug = new SerialDebug();
                serialDebug.PortName = AppSettingsHelper.Configuration["SerialDebugPortName"];
                serialDebug.IPAddress = AppSettingsHelper.Configuration["SerialDebugIPAddress"];
                serialDebug.Port = AppSettingsHelper.Configuration["SerialDebugPort"];
                message.data = serialDebug;
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "读取异常";
            }

            return message;
        }

        [HttpPost]
        [Route("SetSerialDebug")]
        public ResponseMessage SetSerialDebug(SerialDebug serialDebug)
        {

            ResponseMessage message = new ResponseMessage();
            try
            {
                string contentPath = AppDomain.CurrentDomain.BaseDirectory;   //项目根目录
                var filePath = contentPath + "appsettings.json";
                JObject jsonObject;
                using (StreamReader file = new StreamReader(filePath))
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    jsonObject = (JObject)JToken.ReadFrom(reader);
                    jsonObject["SerialDebugPortName"] = serialDebug.PortName;
                    jsonObject["SerialDebugIPAddress"] = serialDebug.IPAddress;
                    jsonObject["SerialDebugPort"] = serialDebug.Port;
                }

                using (var writer = new StreamWriter(filePath))
                using (JsonTextWriter jsonwriter = new JsonTextWriter(writer))
                {
                    jsonObject.WriteTo(jsonwriter);
                }
                GlobalVariables.DebugSerialWebSocketServerSetting.IPAddress = serialDebug.IPAddress;
                GlobalVariables.DebugSerialWebSocketServerSetting.PortName = serialDebug.PortName;
                GlobalVariables.DebugSerialWebSocketServerSetting.Port = serialDebug.Port;
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "更新异常";
            }

            return message;
        }

        [HttpPost]
        [Route("StartSerialDebug")]
        public ResponseMessage StartSerialDebug()
        {
            ResponseMessage message = new ResponseMessage();
            DebugServices debugServices = new DebugServices();
            message = debugServices.StartSerialDebug();
            return message;
        }
        [HttpPost]
        [Route("StopSerialDebug")]
        public ResponseMessage StopSerialDebug()
        {
            ResponseMessage message = new ResponseMessage();
            DebugServices debugServices = new DebugServices();
            message = debugServices.StoptSerialDebug();
            return message;
        }

        [HttpPost]
        [Route("SendSerialData")]
        public ResponseMessage SendSerialData(string data)
        {
            ResponseMessage message = new ResponseMessage();
            try
            {
                if (GlobalVariables.DebugSerialWebSocketServerSetting.PortName == GlobalVariables.IGSerialPortSetting.PortName)
                {
                    byte[] kk = UTools.HexStringToByteArray(data);
                    GlobalVariables.SerialPortServer.SerialPort.Write(kk, 0, kk.Length);
                }
                else if (GlobalVariables.DebugSerialWebSocketServerSetting.PortName == GlobalVariables.SMLIGSerialPortSetting.PortName)
                {
                    byte[] kk = UTools.HexStringToByteArray(data);
                    GlobalVariables.SMLSerialPortServer.SerialPort.Write(kk, 0, kk.Length);
                }
            }
            catch
            {

            }
            return message;
        }
    }
}
