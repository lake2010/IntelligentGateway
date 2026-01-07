
using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Tools;
using Newtonsoft.Json;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Text;

namespace IntelligentGateway.Services
{
    public class CommServices
    {
        public static async Task<WebSocketResponse> ReflectInvoke(WebSocketRequest Request)
        {
            string strRequest = JsonConvert.SerializeObject(Request);
#if DEBUG
            Log.Debug($"ReflectInvoke:" + strRequest);
#endif
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                Type type = Type.GetType("IntelligentGateway.Services.IntelligentGatewayServices");
                var method = type.GetMethod(Request.method, BindingFlags.Static | BindingFlags.Public);
                Task<WebSocketResponse> t = (Task<WebSocketResponse>)method.Invoke(type, new object[] { strRequest });
                response = await t;
            }
            catch (Exception ex)
            {
#if DEBUG
                Log.Debug("ReflectInvoke:" + ex.ToString());
#endif
            }
            if (response != null)
            {
                response.method = Request.method;
                response.req_id = Request.req_id;
            }
            return response;
        }
        public static int GetNextNum(int projectId, string typeId)
        {
            lock (GlobalVariables.NextNumberLock)
            {
                return CommDA.GenNextNum(projectId, typeId);
            }
        }
        public static bool GetDeviceList()
        {
            DeviceInfoDA dA = new DeviceInfoDA();
            //MasterDeviceInfo masterDeviceInfo = dA.GetMasterDeviceInfo();
            List<MasterDeviceInfo> masterDeviceInfo = dA.GetAllMasterDeviceInfo();
            if (masterDeviceInfo != null && masterDeviceInfo.Count > 0)
            {
                GlobalVariables.MasterNO = masterDeviceInfo[0].MNO;
                foreach (var item in masterDeviceInfo)
                {
                    //GlobalVariables.DeviceList.Add(new DeviceMessage { DeviceIP = item.DeviceIP, NO = item.NO, ByteNO = BitConverter.GetBytes(item.NO),SignType=item.SignType });
                    int pid = item.ID;
                    List<SubDeviceInfo> lst = dA.GetSubDeviceInfo(pid);
                    if (lst != null && lst.Count > 0)
                    {
                        foreach (var t in lst)
                        {
                            t.ByteNO = BitConverter.GetBytes(t.SNO);
                            GlobalVariables.DeviceList.Add(t);
                        }
                    }
                }

                return true;
            }
            else return false;
        }

        public static bool SignalPointList()
        {
            SignalPointDA dA = new SignalPointDA();
            List<SignalPoint> list = new List<SignalPoint>();
            try
            {
                list = dA.GetAllPointListData("内呼");
                if (list != null)
                {
                    GlobalVariables.SignalPointList = list;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return true;
            }
        }
        public static bool SendDebugData(string Message)
        {
            try
            {
                if (GlobalVariables.DebugWebSocketServer != null && GlobalVariables.DebugWebSocketServer.IsStarted)
                {
                    Message = DateTime.Now.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss:fff") + "-" + Message;
                    byte[] bytes = Encoding.UTF8.GetBytes(Message);
                    List<IntPtr> sendPtrs = GlobalVariables.DebugWebSocketServer?.GetAllClientIntPtrs;
                    bool success = true;
                    foreach (var sendPtr in sendPtrs)
                    {
                        if (sendPtr != null)
                        {
                            success &= GlobalVariables.DebugWebSocketServer.SendData(sendPtr, bytes, bytes.Length);
                        }
                    }
                    return success;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }

        public static bool SerilSendDebugData(string Message)
        {
            try
            {
                if (GlobalVariables.DebugSerialWebSocketServer != null && GlobalVariables.DebugSerialWebSocketServer.IsStarted)
                {
                    Message = DateTime.Now.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss:fff") + "-" + Message;
                    byte[] bytes = Encoding.UTF8.GetBytes(Message);
                    List<IntPtr> sendPtrs = GlobalVariables.DebugSerialWebSocketServer?.GetAllClientIntPtrs;
                    bool success = true;
                    foreach (var sendPtr in sendPtrs)
                    {
                        if (sendPtr != null)
                        {
                            success &= GlobalVariables.DebugSerialWebSocketServer.SendData(sendPtr, bytes, bytes.Length);
                        }
                    }
                    return success;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }
        public static void RunCommand(string command)
        {
            Process.Start("sudo", command);
        }
    }
}
