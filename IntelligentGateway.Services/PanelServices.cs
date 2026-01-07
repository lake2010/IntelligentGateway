using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Model.Platform;
using IntelligentGateway.Tools;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class PanelServices
    {
        public string ProcessPanelPushInfo(PushRecord record,string ipaddress)
        {

            if (!string.IsNullOrEmpty(record.QRCode))
            {
                string qrContent = record.QRCode;
#if DEBUG
                CommServices.SendDebugData($"Qrcode:{qrContent}");
#endif
                byte[] hex = UTools.HexStringToByteArray(qrContent);
                bool success = IGTCPServerMessageProcess.QRCodeProcess(hex,ipaddress);
                if (success) return "";
                else return "处理二维码数据出错!";
            }
            string personID = record.PersonID;
            PersonInfoDA da = new PersonInfoDA();
            Model.Platform.PersonInfo info = da.GetPersonInfo(personID);
            if (info == null)
            {
                return $"查不到{personID}用户!";
            }
            if (info.personType == 1)//关闭梯控
            {
                string result = ProcessManagerPushInfo(record.DeviceID);
#if DEBUG
                CommServices.SendDebugData($"管理员关闭梯控:{result}");
#endif
                if (!string.IsNullOrEmpty(result))
                {
                    return result;
                }
                else return "";
            }
            string frontDoor = info.frontFloor;
            string backDoor = info.backFloor;
            StringCollection frontsc = Tools.UTools.MakeFloorDataFromField(frontDoor);
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < frontsc.Count; i++)
            {
                if (i == frontsc.Count - 1)
                {
                    stringBuilder.Append(frontsc[i]);
                }
                else stringBuilder.Append(frontsc[i] + ",");
            }
            string filter = stringBuilder.ToString();
            SignalPointDA signDa = new SignalPointDA();
            List<SignalPoint> lst = signDa.GetSignalPointListData(filter, record.DeviceID);
            if (lst == null || lst.Count <= 0) return $"{record.DeviceID}:没有点位表{filter}";
            if (lst.Count == 1)
            {
                IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 2, lst[0].DeviceIP);
            }
            else
            {
                IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
            }
            //StringCollection frontsc = Tools.UTools.MakeFloorDataFromField(frontDoor);
            return "";
        }
        public string ProcessManagerPushInfo(string DeviceID)
        {
            SignalPointDA signalPointDA = new SignalPointDA();
            SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", DeviceID);
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.SNO == signalPoint.SNO && t.LiftMode == 1) return true;
                else return false;
            });
            if (item != null)
            {
                bool success = IGTCPServerMessageProcess.DisableLiftControl(signalPoint, item.DeviceIP);
                if (success)
                {
                    lock (GlobalVariables.EnableControlLock)
                    {
                        ControlClear controlClear = new ControlClear();
                        controlClear.signalPoint = signalPoint;
                        controlClear.subDevice = item;
                        controlClear.ClearTime = DateTime.Now;
                        controlClear.ClearType = 0;
                        GlobalVariables.ControlClears.Add(controlClear);
                    }
                }
            }
            else
            {
                return $"没有找到面板{DeviceID}绑定的CEMS";
            }
            return "";
        }
    }
}
