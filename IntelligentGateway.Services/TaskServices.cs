using HPSocket;
using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Model.Platform;
using IntelligentGateway.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class TaskServices
    {
        public static void Run()
        {   
            DeviceInfoDA deviceInfoDA = new DeviceInfoDA();
            SignalPointDA signalPointDA = new SignalPointDA();
            WebSocketRequest request = new WebSocketRequest();
            Task t = Task.Factory.StartNew(() =>
            {               
                while (true)
                {
                    List<SubDeviceInfo> subDeviceInfos = GlobalVariables.DeviceList; // deviceInfoDA.GetAllSubDeviceInfo();
                    List<PanelDeviceInfo> panelDeviceInfos = deviceInfoDA.GetAllPanelDeviceInfo();
                    List<devStateUpdateRequest> devStateUpdateRequests = new List<devStateUpdateRequest>();
                    foreach (SubDeviceInfo info in subDeviceInfos)
                    {
                        devStateUpdateRequest request = new devStateUpdateRequest();
                        request.deviceID = info.SNO.ToString();
                        request.deviceName = info.DeviceName;
                        PanelDeviceInfo pinfo = panelDeviceInfos.Find(t =>
                        {
                            if(t.DID == info.ID) return true;
                            else return false;
                        });
                        int state = 0;
                        if (pinfo != null)
                        {
                            pinfo.StateID = pinfo.StateID == 1 ? 3 : 5;
                            //info.StateID = info.StateID + pinfo.StateID.Value;
                            state= info.StateID + pinfo.StateID.Value;
                        }
                        else
                        {
                            state = info.StateID;
                        }
                        request.deviceIP = info.DeviceIP;
                        //request.deviceState = info.StateID;
                        request.deviceState = state;
                        devStateUpdateRequests.Add(request);
#if DEBUG
                        //if (info.LiftMode == 1)
                        //{
                        //    SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", info.SNO);
                        //    info.ByteNO = BitConverter.GetBytes(info.SNO);
                        //    IGTCPServerMessageProcess.EnableLiftControl(signalPoint, info);
                        //}
                        //else
                        //{
                        //    SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", info.SNO);
                        //    info.ByteNO = BitConverter.GetBytes(info.SNO);
                        //    IGTCPServerMessageProcess.DisableLiftControl(signalPoint, info);
                        //}
#endif
                    }
                    if (devStateUpdateRequests.Count > 0)
                    {
                        request.req_id = UTools.GetCredNumber();
                        request.method = "devState";
                        request.data = devStateUpdateRequests;
                        string result = JsonConvert.SerializeObject(request);
                        byte[] sendData = System.Text.Encoding.UTF8.GetBytes(result);
                        if (GlobalVariables.IntelligentWebSocketClient != null&&GlobalVariables.IntelligentWebSocketClient.IsConnected)
                        {
                            GlobalVariables.IntelligentWebSocketClient.SendData(sendData);
#if DEBUG
                            CommServices.SendDebugData("RunTask-devState:" + JsonConvert.SerializeObject(request));
#endif

                        }                
                    }
                    Task.Delay(60000).Wait();
                }
            });
        }
    }
}
