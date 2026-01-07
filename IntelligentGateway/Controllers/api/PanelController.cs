using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Services;
using IntelligentGateway.Services.Panel;
using IntelligentGateway.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Logging;
using Newtonsoft.Json;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PanelController : ControllerBase
    {
        [HttpPost]
        [Route("Delete")]
        public ResponseMessage Delete(PanelDeviceInfo t)
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.Delete(t);
        }
        [HttpPost]
        [Route("Insert")]
        public ResponseMessage Insert(PanelDeviceInfo t)
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.Insert(t);
        }
        [HttpPost]
        [Route("SelectAllByFilter")]
        public ResponseMessage SelectAllByFilter(PanelDeviceInfo t, int startindex, int endindex)
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.SelectAllByFilter(t, startindex, endindex);
        }
        [HttpPost]
        [Route("SelectAllData")]
        public ResponseMessage SelectAllData()
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.SelectAllData();
        }
        [HttpPost]
        [Route("SelectByFilter")]
        public ResponseMessage SelectByFilter(PanelDeviceInfo t)
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.SelectByFilter(t);
        }
        [HttpPost]
        [Route("SelectByKey")]
        public ResponseMessage SelectByKey(int Key)
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.SelectByKey(Key);
        }
        [HttpPost]
        [Route("Update")]
        public ResponseMessage Update(PanelDeviceInfo t)
        {
            DaServices<PanelDeviceInfo> services = new DaServices<PanelDeviceInfo>();
            return services.Update(t);
        }

        [HttpPost]
        [Route("PushRecord")]
        public string PushRecord(PushRecord PushRecord)
        {
            if (PushRecord.RecordPass != 0 && PushRecord.RecordPass != 2)
            {
#if DEBUG
                CommServices.SendDebugData($"{PushRecord.DeviceID}认证失败,代码:{PushRecord.RecordType}");
#endif
            }
            string ipaddress = GetRequestIPAdress(this.HttpContext.Request);
            PanelServices panelServices = new PanelServices();
            string result = panelServices.ProcessPanelPushInfo(PushRecord, ipaddress);
            if (!string.IsNullOrEmpty(result))
            {
#if DEBUG
                CommServices.SendDebugData($"{PushRecord.DeviceID}处理PushInfo错误:{result}");
#endif
            }
            bool success = IntelligentGatewayServices.eventRecord(ipaddress, PushRecord);
            if (!success)
            {
#if DEBUG
                CommServices.SendDebugData($"{PushRecord.DeviceID}eventRecord认证回传出错{PushRecord.PersonID}");
#endif
            }
            ReturnRecord message = new ReturnRecord();

            message.Cmd = "PushRecord";
            message.RecordID = PushRecord.RecordID;
            string re = JsonConvert.SerializeObject(message).Replace("cmd", "Cmd").Replace("recordID", "RecordID");
            return re;
        }


        //        public ResponseMessage PushRecord(PushRecord PushRecord)
        //        {
        //            ResponseMessage message = new ResponseMessage();
        //            if (PushRecord.RecordPass != 0 && PushRecord.RecordPass != 2)
        //            {
        //#if DEBUG
        //                CommServices.SendDebugData($"{PushRecord.DeviceID}认证失败,代码:{PushRecord.RecordType}");
        //#endif
        //                message.errcode = 1;
        //                message.errmsg = "认证失败";
        //                return message;
        //            }
        //            string ipaddress = GetRequestIPAdress(this.HttpContext.Request);
        //            PanelServices panelServices = new PanelServices();
        //            string result = panelServices.ProcessPanelPushInfo(PushRecord, ipaddress);
        //            if (!string.IsNullOrEmpty(result))
        //            {
        //                message.errcode = 1;
        //                message.errmsg = result;
        //#if DEBUG
        //                CommServices.SendDebugData($"{PushRecord.DeviceID}处理PushInfo错误:{result}");
        //#endif
        //                return message;
        //            }
        //            bool success = IntelligentGatewayServices.eventRecord(ipaddress, PushRecord);
        //            if (!success)
        //            {
        //                message.errcode = 1;
        //                message.errmsg = "认证回传出错!";
        //#if DEBUG
        //                CommServices.SendDebugData($"{PushRecord.DeviceID}eventRecord认证回传出错{PushRecord.PersonID}");
        //#endif
        //            }
        //            return message;
        //        }

        //[HttpPost]
        //[Route("PushRecord")]
        //public string PushRecord(PushRecord PushRecord)
        //{
        //    string re = string.Empty;
        //    ReturnRecord message = new ReturnRecord();
        //    Log.Debug("人脸信息" + JsonConvert.SerializeObject(PushRecord));
        //    message.Cmd = "PushRecord";
        //    message.RecordID = PushRecord.RecordID;
        //    re = JsonConvert.SerializeObject(message).Replace("cmd","Cmd").Replace("recordID", "RecordID");
        //    return re;
        //}
        [HttpPost]
        [Route("SetCallBack")]
        public async Task<ResponseMessage> SetCallBack(string IPAddress, SetCallBack SetCallBack)
        {
            ResponseMessage message = new ResponseMessage();
            SyncDataServices syncDataServices = new SyncDataServices();
            PanelResponseMessage panelmessege = await syncDataServices.SetCallBack(SetCallBack, IPAddress);
            if (panelmessege.result != 0)
            {
                message.errcode = panelmessege.result;
                message.errmsg = "面板设置CallBack出错!";
            }
            return message;
        }
        [HttpPost]
        [Route("HeartBeat")]
        public ResponseMessage HeartBeat(HeartBeat HeartBeat)
        {
            ResponseMessage message = new ResponseMessage();
            string ipaddress = GetRequestIPAdress(this.HttpContext.Request);
#if DEBUG
            CommServices.SendDebugData($"{HeartBeat.DeviceID}:{ipaddress}");
#endif

            bool success = PanelDeviceInfoServices.ProcessHeartBeat(HeartBeat.DeviceID, ipaddress);
            if (!success)
            {
                message.errcode = 1;
                message.errmsg = "心跳处理出错!";
            }
            return message;
        }
        private string GetRequestIPAdress(HttpRequest request)
        {
            string ipaddress = request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (string.IsNullOrEmpty(ipaddress))
            {
                ipaddress = request.HttpContext.Connection.RemoteIpAddress.ToString();
                if (ipaddress.Contains("::ffff:"))
                {
                    ipaddress = ipaddress.Replace("::ffff:", "");
                }
            }
            return ipaddress;
        }
    }
}
