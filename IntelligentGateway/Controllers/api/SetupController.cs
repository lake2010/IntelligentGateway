using IntelligentGateway.Model;
using IntelligentGateway.Services;
using IntelligentGateway.SmartCommunity.BUS;
using IntelligentGateway.SmartCommunity.Model;
using IntelligentGateway.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.IO;
using System.IO.Pipelines;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using NetInfo = IntelligentGateway.Model.NetInfo;
using ResponseMessage = IntelligentGateway.Model.ResponseMessage;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetupController : ControllerBase
    {
        IHostEnvironment _env;
        public SetupController(IHostEnvironment hostEnvironment) { this._env = hostEnvironment; }

        [HttpPost]
        [Route("SetProjectSetting")]
        public ResponseMessage SetProjectSetting(ProjectSettings Settings)
        {
            ResponseMessage message = new ResponseMessage();
            try
            {
                string json = JsonConvert.SerializeObject(Settings);
                try
                {
                    System.IO.File.WriteAllText(_env.ContentRootPath + @"projectsettings.json", json);
                }
                catch (Exception ex)
                {
                    message.errcode = 1;
                    message.errmsg = ex.Message;
                }
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "查询网络信息异常";
            }

            return message;
        }
        [HttpPost]
        [Route("GetProjectSetting")]
        public ResponseMessage GetProjectSetting()
        {
            ResponseMessage message = new ResponseMessage();
            try
            {
                string json = System.IO.File.ReadAllText(_env.ContentRootPath + @"projectsettings.json");
                ProjectSettings settings = JsonConvert.DeserializeObject<ProjectSettings>(json);
                message.data = settings;
            }
            catch (Exception ex)
            {
                message.errcode = 1;
                message.errmsg = ex.Message;
            }
            return message;
        }
        [HttpPost]
        [Route("SetNetInfo")]
        public ResponseMessage SetNetInfo(List<NetInfo> NetInfos)
        {
            ResponseMessage message = new ResponseMessage();
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                message.errcode = 1;
                message.errmsg = "windows平台,请从界面设置!";
                return message;
            }
            try
            {
                foreach (NetInfo netInfo in NetInfos)
                {
                    string value = string.Empty;
                    string[] array = netInfo.MaskAddress.Replace(" ", "").Split('.');
                    for (int i = 0; i < array.Length; i++)
                    {
                        value += Convert.ToString(Convert.ToInt32(array[i]), 2);
                    }
                    value = value.PadRight(32, '0');

                    string keyWord = "1";
                    int index = 0;
                    int count = 0;
                    while ((index = value.IndexOf(keyWord, index)) != -1)
                    {
                        count++;
                        index = index + keyWord.Length;
                    }
                    netInfo.MaskAddress = count.ToString();
                }
                bool result = UpdateJMNetInfo(NetInfos);
                if (result)
                {
                    message.errcode = 0;
                }
                else
                {
                    message.errcode = 1;
                    message.errmsg = "修改失败";
                }
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "查询网络信息异常";
            }

            return message;
        }
        [HttpPost]
        [Route("GetNetInfo")]
        public ResponseMessage GetNetInfo()
        {
            ResponseMessage message = new ResponseMessage();
            try
            {
                SetupServices setupServices = new SetupServices();
                message = setupServices.GetAllNetworkInterface();
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "查询网络信息异常";
            }

            return message;
        }
        public bool UpdateJMNetInfo(List<NetInfo> NetInfos)
        {
            try
            {
                using (FileStream fileStream = new FileStream("/etc/netplan/00-installer-config.yaml", FileMode.Open, FileAccess.Write, FileShare.Write))
                {
                    fileStream.Seek(0, SeekOrigin.Begin);
                    fileStream.SetLength(0);
                    using (StreamWriter streamWriter = new StreamWriter(fileStream))
                    {
                        streamWriter.WriteLine("network:");
                        streamWriter.WriteLine("  version: 2");
                        streamWriter.WriteLine("  ethernets:");
                        foreach (var t in NetInfos)
                        {
                            streamWriter.WriteLine("    " + t.Name + ":");
                            streamWriter.WriteLine("      dhcp4: false");
                            streamWriter.WriteLine("      addresses: [" + t.IPAddress + "/" + t.MaskAddress + "]");
                            streamWriter.WriteLine("      gateway4: " + t.GateWay);
                            streamWriter.WriteLine("      nameservers: ");
                            streamWriter.WriteLine("         addresses: [" + t.DNS + "]");
                            //streamWriter.WriteLine("        - to: 0.0.0.0/0");
                            //streamWriter.WriteLine("          via: " + t.GateWay);
                            //streamWriter.WriteLine("          metric: 150");
                            //streamWriter.WriteLine("      optional: true");
                        }
                        if (NetInfos.Count == 1)
                        {
                            streamWriter.WriteLine("    enp3s0:");
                            streamWriter.WriteLine("      dhcp4: false");
                            streamWriter.WriteLine("      addresses: [192.168.2.88/24]");
                            streamWriter.WriteLine("      gateway4: 192.168.2.1");
                            streamWriter.WriteLine("      nameservers: ");
                            streamWriter.WriteLine("         addresses: [8.8.8.8]");
                        }
                        fileStream.Flush();
                        streamWriter.Close();
                    }
                    fileStream.Close();
                }
                RunCommand("netplan apply");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void RunCommand(string command)
        {
            Process.Start("sudo", command);
        }

        [HttpPost]
        [Route("QueryAllMachineInfo")]
        public ResponseMessage QueryAllMachineInfo()
        {
            ResponseMessage message = new ResponseMessage();
            try
            {
                List<MachineTypeInfo> infos = new List<MachineTypeInfo>();
                //创建xml文档
                XmlDocument xmldoc = new XmlDocument();

                //导入指定xml文件
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreComments = true;//忽略文档里面的注释，注释也是节点，但是无法转换成XmlElement，所以这里不忽略，下面转换就报错
                                               //XmlReader是用liu需要using包起来，读完释放资源，防止占用
                using (XmlReader reader = XmlReader.Create("MachineInfo.xml", settings))
                {
                    xmldoc.Load(reader);
                }

                //获取根节点
                XmlElement areaxml = xmldoc.DocumentElement;

                //遍历根节点的子节点
                foreach (XmlElement area in areaxml.ChildNodes)
                {
                    MachineTypeInfo machineTypeInfo = new MachineTypeInfo();

                    foreach (XmlElement child in area.ChildNodes)
                    {
                        if (child.Name == "Type")
                        {
                            machineTypeInfo.Type = child.InnerText;
                        }
                        else if (child.Name == "MachineName")
                        {
                            machineTypeInfo.MachineName = child.InnerText;
                        }

                    }
                    infos.Add(machineTypeInfo);
                }
                message.data = infos;
            }
            catch (Exception ex)
            {

            }
            return message;
        }


        [HttpPost]
        [Route("UpdateElevatorInfo")]
        public ResponseMessage UpdateElevatorInfo(ElevatorInfo elevatorInfo)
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
                    jsonObject["RoomId"] = elevatorInfo.RoomId;
                    jsonObject["OutWaitTime"] = elevatorInfo.OutWaitTime;
                    jsonObject["BuildId"] = elevatorInfo.BuildId;
                    jsonObject["UnitId"] = elevatorInfo.UnitId;
                    jsonObject["CheckBuild"] = elevatorInfo.CheckBuild;
                }

                using (var writer = new StreamWriter(filePath))
                using (JsonTextWriter jsonwriter = new JsonTextWriter(writer))
                {
                    jsonObject.WriteTo(jsonwriter);
                }
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "更新异常";
            }

            return message;
        }

        [HttpPost]
        [Route("QueryElevatorInfo")]
        public ResponseMessage QueryElevatorInfo()
        {

            ResponseMessage message = new ResponseMessage();
            try
            {
                ElevatorInfo elevatorInfo = new ElevatorInfo();
                elevatorInfo.OutWaitTime = Convert.ToInt32(AppSettingsHelper.Configuration["OutWaitTime"]);
                elevatorInfo.RoomId = AppSettingsHelper.Configuration["RoomId"];
                elevatorInfo.BuildId = AppSettingsHelper.Configuration["BuildId"];
                elevatorInfo.UnitId = AppSettingsHelper.Configuration["UnitId"];
                elevatorInfo.CheckBuild = int.Parse(AppSettingsHelper.Configuration["CheckBuild"]);
                message.data = elevatorInfo;
            }
            catch
            {
                message.errcode = 1;
                message.errmsg = "读取异常";
            }

            return message;
        }

       
    }

}
