using Google.Protobuf.WellKnownTypes;
using HPSocket;
using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Model.Platform;
using IntelligentGateway.Services.Panel;
using IntelligentGateway.Tools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Net;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZstdSharp.Unsafe;

namespace IntelligentGateway.Services
{
    public class IntelligentGatewayServices
    {
        #region Websocket
        public static bool StartIGWebSocketClient()
        {
            try
            {
                if (string.IsNullOrEmpty(GlobalVariables.MasterNO)) { return false; }
                string IpAddress = GlobalVariables.IGWebSocketServerSetting.IPAddress;
                string Port = GlobalVariables.IGWebSocketServerSetting.Port;
                if (string.IsNullOrEmpty(IpAddress))
                {
                    return true;
                }
                string host = string.Empty;
                if (string.IsNullOrEmpty(Port))
                {
                    host = IpAddress;
                }
                else
                {
                    host = $"{IpAddress}:{Port}";
                }
                host = host + "/lift/" + GlobalVariables.MasterNO;
                GlobalVariables.IntelligentWebSocketClient = new WebSocketClient(host);
                GlobalVariables.IntelligentWebSocketClient.OnWSText += IntelligentWebSocketClient_OnWSText;
                bool result = GlobalVariables.IntelligentWebSocketClient.Start();
                return result;
            }
            catch
            {
                return false;
            }
        }
        public static bool StartTPWebSocketServer()
        {
            try
            {
                string IpAddress = GlobalVariables.TPWebSocketServerSetting.IPAddress;
                string Port = GlobalVariables.TPWebSocketServerSetting.Port;
                if (string.IsNullOrEmpty(IpAddress))
                {
                    return true;
                }
                string host = string.Empty;
                if (string.IsNullOrEmpty(Port))
                {
                    host = IpAddress;
                }
                else
                {
                    host = $"{IpAddress}:{Port}";
                }

                GlobalVariables.IntelligentWebSocketServer = new TPWebsocketServer(host);
                bool result = GlobalVariables.IntelligentWebSocketServer.Start();
                return result;
            }
            catch
            {
                return false;
            }
        }
        private static void IntelligentWebSocketClient_OnWSText(HPSocket.IWebSocketAgent sender, IntPtr connId, byte[] data)
        {
            if (data.Length > 0)
            {
                WSMessageProcess.ProcessClientSendMessage(sender, connId, data);
            }
        }
        public static async Task<WebSocketResponse> queryInfo(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);

                if (request != null)
                {
                    DeviceInfoDA deviceInfoDA = new DeviceInfoDA();
                    MasterDeviceInfo mInfo = deviceInfoDA.GetMasterDeviceInfo();
                    List<SubDeviceInfo> sInfo = deviceInfoDA.GetSubDeviceInfo(mInfo.ID);
                    List<Model.Platform.DeviceInfo> deviceInfos = new List<Model.Platform.DeviceInfo>();
                    foreach (var st in sInfo)
                    {
                        Model.Platform.DeviceInfo device = new Model.Platform.DeviceInfo();
                        device.stateIntervalTime = st.StateIntervalTime.HasValue ? st.StateIntervalTime.Value : 0;
                        device.deviceID = st.SNO.ToString();
                        device.deviceIP = st.DeviceIP;
                        device.devDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        device.deviceState = st.StateID == 1 ? 0 : 1;
                        device.errNO = 0;
                        device.eventReportEnabled = st.EventReportEnabled.HasValue ? st.EventReportEnabled.Value : 0;
                        device.liftMode = st.LiftMode.HasValue ? st.LiftMode.Value : 0;
                        deviceInfos.Add(device);
                    }
                    response.code = 0;
                    response.msg = "success";
                    response.data = deviceInfos;
                }
                else
                {
                    response.code = 1;
                    response.msg = "无数据!";
                }

            }
            catch (Exception ex)
            {
                response.code = 2;
                response.msg = "json数据格式有问题!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> setParameter(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
                JToken token = (JToken)request.data;
                List<Model.SubDeviceInfo> data = token.ToObject<List<SubDeviceInfo>>();

                if (request != null && data != null)
                {
                    DeviceInfoDA deviceInfoDA = new DeviceInfoDA();
                    bool restart = false;
                    List<setParameterResponse> lst = new List<setParameterResponse>();
                    foreach (SubDeviceInfo info in data)
                    {
                        info.SNO = ushort.Parse(info.DeviceID);
                        info.ByteNO = BitConverter.GetBytes(info.SNO);
                        bool success = deviceInfoDA.UpdateSubDeviceInfo(info);
                        setParameterResponse setParameterResponse = new setParameterResponse();
                        if (success)
                        {
                            setParameterResponse.errNO = 0;
                            SubDeviceInfo sinfo = GlobalVariables.DeviceList.Find(t => { if (t.SNO == info.SNO) return true; else return false; });
                            if (sinfo != null)
                            {
                                sinfo.StateIntervalTime = info.StateIntervalTime;
                                sinfo.EventReportEnabled = info.EventReportEnabled;
                                sinfo.LiftMode = info.LiftMode;
                                if (sinfo.LiftMode == 0)
                                {
                                    SignalPointDA signalPointDA = new SignalPointDA();
                                    SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", info.SNO);
                                    IGTCPServerMessageProcess.DisableLiftControl(signalPoint, sinfo);
                                }
                                else
                                {
                                    SignalPointDA signalPointDA = new SignalPointDA();
                                    SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", info.SNO);
                                    IGTCPServerMessageProcess.EnableLiftControl(signalPoint, sinfo);
                                }
                                if (info.DevRestart == 1) restart = true;
#if DEBUG
                                Log.Debug($"setParameter:{JsonConvert.SerializeObject(sinfo)}");
#endif
                            }
                            else
                            {
#if DEBUG
                                Log.Debug($"setParameter:没有找到设备:{info.DeviceID}，请检查设备是否在线!");
#endif
                            }
                        }
                        else
                        {
                            setParameterResponse.errNO = 1;
                        }
                        setParameterResponse.deviceID = info.SNO.ToString();

                        lst.Add(setParameterResponse);
                    }
                    response.code = 0;
                    response.msg = "success";
                    response.data = lst;
                    if (restart) CommServices.RunCommand("reboot");
                }
                else
                {
                    response.code = 1;
                    response.msg = "无数据!";
                }

            }
            catch (Exception ex)
            {
                response.code = 2;
                response.msg = "json格式有问题!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> savePerson(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
                JToken token = (JToken)request.data;
                savePersonRequest data = token.ToObject<savePersonRequest>();

                if (request != null && data != null)
                {
                    List<savePersonResponse> lst = new List<savePersonResponse>();
                    DeviceInfoDA da = new DeviceInfoDA();
                    SyncDataServices syncDataServices = new SyncDataServices();
                    PersonInfoDA personInfoDA = new PersonInfoDA();
                    foreach (var device in data.deviceInfos)
                    {
                        string deviceid = device.deviceID;
                        string PanelIP = string.Empty;
                        if (!string.IsNullOrEmpty(device.deviceName))
                        {
                            PanelIP = da.GetPanelIP(deviceid, device.deviceName);
                        }
                        else
                        {
                            PanelIP = da.GetPanelIP(deviceid);
                        }
                        if (string.IsNullOrEmpty(PanelIP))
                        {
                            response.code = 1;
                            response.msg = $"{device.deviceID}找不到面板IP!";
                            return response;
                        }
                        foreach (var person in data.personInfos)
                        {
                            string personid = person.personID;
                            savePersonResponse savePersonResponse = new savePersonResponse();
                            if (!string.IsNullOrEmpty(person.personPhoto))
                            {
                                SavePersonPicture picture = new SavePersonPicture();
                                picture.@params = new PictureInfo();
                                picture.@params.PersonID = person.personID;
                                picture.@params.Picture = person.personPhoto;
                                picture.Token = GlobalVariables.Token;
                                PanelResponseMessage picturemessage = await syncDataServices.SavePersonPicture(picture, PanelIP);
                                savePersonResponse.errNO = picturemessage.result;
                                savePersonResponse.personID = person.personID;
                                savePersonResponse.deviceID = device.deviceID;
                                savePersonResponse.deviceName = device.deviceName;
                            }
                            if (savePersonResponse.errNO == 0)
                            {
                                SavePerson savePerson = new SavePerson();
                                savePerson.@params = new Model.Panel.PersonInfo();
                                savePerson.@params.ICCardID = person.cardNO;
                                savePerson.@params.ExpireTime = (long)(DateTime.Parse(person.endTime).ToUniversalTime() - new DateTime(1970, 1, 1)).TotalSeconds;
                                savePerson.@params.PersonID = person.personID;
                                savePerson.@params.EffectiveTime = (long)(DateTime.Parse(person.startTime).ToUniversalTime() - new DateTime(1970, 1, 1)).TotalSeconds;
                                savePerson.@params.Authority = 1;
                                savePerson.@params.DepartID = 1;
                                savePerson.@params.Gender = person.sex;
                                savePerson.@params.PersonName = person.personName;
                                savePerson.Token = GlobalVariables.Token;
                                savePersonResponse.personID = person.personID;
                                savePersonResponse.deviceID = device.deviceID;
                                savePersonResponse.deviceName = device.deviceName;
                                PanelResponseMessage message = await syncDataServices.SavePerson(savePerson, PanelIP);
                                if (message.result == 0)
                                {
                                    bool success = personInfoDA.InsertUpdate(person);
                                    if (!success)
                                    {
                                        response.code = 2;
                                        response.msg = "插入员工数据错误!";
                                        savePersonResponse.errNO = 1;
                                    }
                                }
                                else
                                {
                                    response.code = 3;
                                    response.msg = "下发员工资料失败!";
                                    savePersonResponse.errNO = message.result;
                                }
                            }
                            else
                            {
                                response.code = 4;
                                response.msg = "下发图片错误!";
                            }
                            lst.Add(savePersonResponse);
                        }
                    }
                    response.msg = string.IsNullOrEmpty(response.msg) ? "success" : response.msg;
                    response.data = lst;
                }
                else
                {
                    response.code = 1;
                    response.msg = "无数据";
                }

            }
            catch (Exception ex)
            {
#if DEBUG                
                CommServices.SendDebugData($"savePerson:{ex.ToString()}");
#endif
                response.code = 2;
                response.msg = "json格式有问题!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> delPerson(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
                JToken token = (JToken)request.data;
                delPersonRequest data = token.ToObject<delPersonRequest>();
                if (request != null && data != null)
                {
                    List<savePersonResponse> lst = new List<savePersonResponse>();
                    DeviceInfoDA da = new DeviceInfoDA();
                    SyncDataServices syncDataServices = new SyncDataServices();
                    PersonInfoDA personInfoDA = new PersonInfoDA();
                    foreach (var device in data.deviceInfos)
                    {
                        string deviceid = device.deviceID;
                        string PanelIP = string.Empty;
                        if (!string.IsNullOrEmpty(device.deviceName))
                        {
                            PanelIP = da.GetPanelIP(deviceid, device.deviceName);
                        }
                        else
                        {
                            PanelIP = da.GetPanelIP(deviceid);
                        }
                        if (string.IsNullOrEmpty(PanelIP))
                        {
                            response.code = 1;
                            response.msg = $"{device.deviceID}找不到面板IP!";
                            return response;
                        }
                        foreach (var person in data.personInfos)
                        {
                            string personid = person.personID;
                            SavePerson savePerson = new SavePerson()
                            {
                                @params = new Model.Panel.PersonInfo { PersonID = personid },
                                Token = GlobalVariables.Token
                            };
                            PanelResponseMessage message = await syncDataServices.DeletePerson(savePerson, PanelIP);
                            savePersonResponse savePersonResponse = new savePersonResponse()
                            {
                                errNO = message.result,
                                personID = person.personID,
                                deviceID = device.deviceID,
                                deviceName = device.deviceName
                            };
                            //if (message.result == 0) 数据可能也在其他设备上问题，暂时不删除.
                            //{
                            //    bool success = personInfoDA.DeletePerson(personid);
                            //    if(!success)
                            //    {
                            //        response.code = 2;
                            //        response.msg = "删除员工数据错误!";
                            //        savePersonResponse.errNO = 1;
                            //    }
                            //}                            
                            lst.Add(savePersonResponse);
                        }
                    }
                    response.code = 0;
                    response.msg = "success";
                    response.data = lst;
                }
                else
                {
                    response.code = 1;
                    response.msg = "无数据!";
                }
            }
            catch (Exception ex)
            {
                response.code = 2;
                response.msg = "json格式有问题!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> clearPerson(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
                JToken token = (JToken)request.data;
                List<deviceInfoRequest> data = token.ToObject<List<deviceInfoRequest>>();

                if (request != null && data != null)
                {
                    List<savePersonResponse> lst = new List<savePersonResponse>();
                    DeviceInfoDA da = new DeviceInfoDA();
                    SyncDataServices syncDataServices = new SyncDataServices();
                    PersonInfoDA personInfoDA = new PersonInfoDA();
                    foreach (var device in data)
                    {
                        string deviceid = device.deviceID;
                        string PanelIP = string.Empty;
                        if (!string.IsNullOrEmpty(device.deviceName))
                        {
                            PanelIP = da.GetPanelIP(deviceid, device.deviceName);
                        }
                        else
                        {
                            PanelIP = da.GetPanelIP(deviceid);
                        }
                        List<Model.Platform.PersonInfo> infos = personInfoDA.GetAllPerson();
                        foreach (var person in infos)
                        {
                            string personid = person.personID;
                            SavePerson savePerson = new SavePerson()
                            {
                                @params = new Model.Panel.PersonInfo { PersonID = personid },
                                Token = GlobalVariables.Token
                            };
                            PanelResponseMessage message = await syncDataServices.DeletePerson(savePerson, PanelIP);
                            savePersonResponse savePersonResponse = new savePersonResponse()
                            {
                                errNO = message.result,
                                deviceID = device.deviceID,
                                deviceName = device.deviceName
                            };
                            lst.Add(savePersonResponse);
                        }
                    }
                    response.code = 0;
                    response.msg = "success";
                    response.data = lst;
                }
                else
                {
                    response.code = 1;
                    response.msg = "无数据!";
                }

            }

            catch (Exception e)
            {
                response.code = 2;
                response.msg = "json数据格式问题!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> keepDoor(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
                JToken token = (JToken)request.data;
                keepDoorRequest data = token.ToObject<keepDoorRequest>();

                if (request != null && data != null)
                {
                    SubDeviceInfo info = GlobalVariables.DeviceList.Find(t => { if (t.SNO == int.Parse(data.deviceID)) return true; else return false; });
                    SignalPointDA dA = new SignalPointDA();
                    SignalPoint signalPoint = dA.GetSignalPointDataFromClass("开门控制", info.SignClassID);
                    bool success = false;
                    if (data.keepOpenDoor == 1)
                        success = IGTCPServerMessageProcess.ProcessKeepOpenDoor(signalPoint, info);
                    else
                        success = IGTCPServerMessageProcess.ProcessCancelOpenDoor(signalPoint, info);
                    if (success)
                    {
                        response.code = 0;
                        response.msg = "success";
                    }
                    else
                    {
                        response.code = 1;
                        response.msg = "发送开门保持信号错误!";
                    }
                }
            }
            catch (Exception ex)
            {
                response.code = 1;
                response.msg = "json格式不对!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> carCall(string JsonInfo)
        {
            WebSocketResponse response = new WebSocketResponse();
            try
            {
                WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
                JToken token = (JToken)request.data;
                carCallRequest data = token.ToObject<carCallRequest>();
                if (request != null && data != null)
                {
                    SubDeviceInfo info = GlobalVariables.DeviceList.Find(t => { if (t.SNO == int.Parse(data.deviceID)) return true; else return false; });
                    SignalPointDA da = new SignalPointDA();
                    SignalPoint point = da.GetSignalPointData(data.desDoor, 0, 0);//物理楼层
                    bool success = IGTCPServerMessageProcess.ProcessInCallMultiFloor(new List<SignalPoint>() { point }, 2, info.DeviceIP);
                    if (success)
                    {
                        response.code = 0;
                        response.msg = "success";
                    }
                    else
                    {
                        response.code = 1;
                        response.msg = "发送内呼出错!";
                    }

                }
                else
                {
                    response.code = 1;
                    response.msg = "无数据!";
                }
            }
            catch (Exception ex)
            {
                response.code = 2;
                response.msg = "json数据有问题!";
            }
            return response;
        }
        public static async Task<WebSocketResponse> devStateUpdate(string JsonInfo)//第三方调用回来数据，只需记录
        {
            return null;
        }
        public static bool eventRecord(string PanelIP, PushRecord pushRecord)
        {
            WebSocketRequest request = new WebSocketRequest();
            eventRecordRequest eventRecordRequest = new eventRecordRequest();
            PanelDeviceInfoDA deviceInfoDA = new PanelDeviceInfoDA();
            ushort iDeviceID = deviceInfoDA.GetDeviceIDFromPanel(PanelIP);
            if (iDeviceID <= 0)
            {
#if DEBUG                
                CommServices.SendDebugData($"eventRecord-PanelIP关联不到iDeviceID:{PanelIP}:{JsonConvert.SerializeObject(pushRecord)}");
#endif
                return true;
            }
            var item = GlobalVariables.DeviceList.Find(t => { if (t.SNO == iDeviceID && t.EventReportEnabled == 1) return true; else return false; });
            if (item == null)
            {
#if DEBUG
                CommServices.SendDebugData($"eventRecord:推送没有启用或者DeviceList里没有设备号:SNO:{iDeviceID}:{JsonConvert.SerializeObject(pushRecord)}");
#endif
                return true;
            }
            eventRecordRequest.deviceID = iDeviceID.ToString();
            eventRecordRequest.recordTime = UTools.ConvertTimestampToDate(pushRecord.RecordTime).ToString("yyyy-MM-dd HH:mm:ss");
            eventRecordRequest.personID = pushRecord.PersonID;
            eventRecordRequest.verifyMode = pushRecord.RecordType;
            eventRecordRequest.verifyDeviceID = pushRecord.DeviceID;
            eventRecordRequest.capturePic = pushRecord.RecordPicture;
            request.req_id = UTools.GetCredNumber();
            request.method = "eventRecord";
            request.data = eventRecordRequest;
            string result = JsonConvert.SerializeObject(request);
            byte[] sendData = System.Text.Encoding.UTF8.GetBytes(result);
            bool success = GlobalVariables.IntelligentWebSocketClient.SendData(sendData);
#if DEBUG
            if (!success)
                Log.Debug($"eventRecord:{PanelIP}:{result}");
            CommServices.SendDebugData($"eventRecord:{PanelIP}:{result}");
#endif
            return success;
        }
        public static WebSocketResponse liftStatus(string JsonInfo)
        {
            return null;
        }
        public static WebSocketResponse getDateTime(string JsonInfo)
        {
            WebSocketRequest request = JsonConvert.DeserializeObject<WebSocketRequest>(JsonInfo);
            JToken token = (JToken)request.data;
            getDateTimeResponse data = token.ToObject<getDateTimeResponse>();
            return null;
        }
        public static void sendDevStateUpdate(string IPAddress, int DeviceState)
        {
            WebSocketRequest request = new WebSocketRequest();
            devStateUpdateRequest devStateUpdateRequest = new devStateUpdateRequest();
            DeviceInfoDA deviceInfoDA = new DeviceInfoDA();
            SubDeviceInfo info = deviceInfoDA.GetSubDeviceInfo(IPAddress);
            if (info == null)
            {
#if DEBUG
                CommServices.SendDebugData($"CEMS:{IPAddress}设备未登记!");
#endif
                return;
            }
            info.ByteNO = BitConverter.GetBytes(info.SNO);
            if (info != null && info.SNO > 0) deviceInfoDA.UpdateDeviceState(IPAddress, DeviceState);
            else return;
            return;//取消状态变更改为定时发送状态
            var device = GlobalVariables.DeviceList.Find(t => { if (t.DeviceIP.Equals(IPAddress)) return true; else return false; });
            if (device != null) device.StateID = DeviceState;
            //if (DeviceState == 1)
            //{                
            //    if (device == null) GlobalVariables.DeviceList.Add(info);
            //}
            //else
            //{
            //    if (device != null) GlobalVariables.DeviceList.Remove(device);               
            //}

            devStateUpdateRequest.deviceID = info.SNO.ToString();
            devStateUpdateRequest.deviceState = DeviceState == 1 ? 0 : 1;
            devStateUpdateRequest.deviceIP = IPAddress;
            List<devStateUpdateRequest> lst = new List<devStateUpdateRequest>();
            lst.Add(devStateUpdateRequest);
            request.req_id = UTools.GetCredNumber();
            request.method = "devStateUpdate";
            request.data = lst;
            string result = JsonConvert.SerializeObject(request);
            byte[] sendData = System.Text.Encoding.UTF8.GetBytes(result);
            if (GlobalVariables.IntelligentWebSocketClient != null)
                GlobalVariables.IntelligentWebSocketClient.SendData(sendData);
        }
        #endregion
        #region SerialPort
        public static bool StartSerialPort()
        {
            DoorSerial();
            //DSFSerial();
            SMLSerial();
            return true;
        }

        public static bool DoorSerial()
        {
            try
            {
                string strPortName = GlobalVariables.IGSerialPortSetting.PortName;
                if (string.IsNullOrEmpty(strPortName)) return true;
                string strBaudRate = GlobalVariables.IGSerialPortSetting.BaudRate;
                string strDataBits = GlobalVariables.IGSerialPortSetting.DataBits;
                string strParity = GlobalVariables.IGSerialPortSetting.Parity;
                string strStopBits = GlobalVariables.IGSerialPortSetting.StopBits;
                GlobalVariables.SerialPortServer = new SerialPortServer(strPortName, strBaudRate, strDataBits, strParity, strStopBits);
                GlobalVariables.SerialPortServer.SerialPort.DataReceived += SerialPort_DataReceived;
                bool result = GlobalVariables.SerialPortServer.Open();
                return result;
            }
            catch (Exception ex)
            {
                Log.Debug("门口机串口打开失败：" + ex.ToString());
                return false;
            }
        }

        public static bool DSFSerial()
        {
            try
            {
                string strPortName = GlobalVariables.DSFIGSerialPortSetting.PortName;
                if (string.IsNullOrEmpty(strPortName)) return true;
                string strBaudRate = GlobalVariables.DSFIGSerialPortSetting.BaudRate;
                string strDataBits = GlobalVariables.DSFIGSerialPortSetting.DataBits;
                string strParity = GlobalVariables.DSFIGSerialPortSetting.Parity;
                string strStopBits = GlobalVariables.DSFIGSerialPortSetting.StopBits;
                GlobalVariables.DSFSerialPortServer = new SerialPortServer(strPortName, strBaudRate, strDataBits, strParity, strStopBits);
                GlobalVariables.DSFSerialPortServer.SerialPort.DataReceived += DSFSerialPort_DataReceived;
                bool result = GlobalVariables.DSFSerialPortServer.Open();
                return result;
            }
            catch (Exception ex)
            {
                Log.Debug("第三方串口打开失败：" + ex.ToString());
                return false;
            }
        }

        public static bool SMLSerial()
        {
            try
            {
                string strPortName = GlobalVariables.SMLIGSerialPortSetting.PortName;
                if (string.IsNullOrEmpty(strPortName)) return true;
                string strBaudRate = GlobalVariables.SMLIGSerialPortSetting.BaudRate;
                string strDataBits = GlobalVariables.SMLIGSerialPortSetting.DataBits;
                string strParity = GlobalVariables.SMLIGSerialPortSetting.Parity;
                string strStopBits = GlobalVariables.SMLIGSerialPortSetting.StopBits;
                GlobalVariables.SMLSerialPortServer = new SerialPortServer(strPortName, strBaudRate, strDataBits, strParity, strStopBits);
                GlobalVariables.SMLSerialPortServer.SerialPort.DataReceived += SMLSerialPort_DataReceived;
                bool result = GlobalVariables.SMLSerialPortServer.Open();
                return result;
            }
            catch (Exception ex)
            {
                Log.Debug("通力串口打开失败：" + ex.ToString());
                return false;
            }
        }

        public static List<byte> all_data = new List<byte>();
        public static int pSerialPortRecv_S0_1;

        private static void SerialPort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                SerialPort sp = (SerialPort)sender;
                int count = sp.BytesToRead;
                if (count <= 0) return;
                byte[] data = new byte[count];
                sp.Read(data, 0, data.Length);
                if (all_data.Count > 500)
                {
                    all_data.RemoveRange(0, 150);
                }
                for (int i = 0; i < data.Length; i++)
                {
                    all_data.Add(data[i]);
                }
                string strDebug = UTools.ToHexs(data, " ");
                string str = $"seriralport recevice data:{strDebug}";
                if (GlobalVariables.DebugSerialWebSocketServerSetting.PortName == GlobalVariables.IGSerialPortSetting.PortName)
                {
                    CommServices.SerilSendDebugData(str);
                }
                CommServices.SendDebugData(str);

                byte[] data_1 = new byte[22];
                while (true)
                {
                    int start = -1;
                    if (all_data.Count >= 22)
                    {
                        try
                        {
                            start = all_data.FindIndex(x => x == 0x02);
                            if (start < 0)
                            {
                                break;
                            }
                            else
                            {
                                if (start > 0 && all_data.Count >= start + 22)
                                {
                                    all_data.RemoveRange(0, start);
                                }
                                if (all_data.Count >= 22)
                                {
                                    if (all_data[0] == 0x02 && all_data[21] == 0x03)
                                    {
                                        Array.Copy(all_data.ToArray(), 0, data_1, 0, 22);
                                        all_data.RemoveRange(0, 22);
                                    }
                                    else
                                    {
                                        all_data.RemoveRange(0, 1);
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    else
                        break;
                }
                if (data_1[0] == 0x02 && data_1[21] == 0x03)
                {
                    SerialMCMessageProcess.ProcessSMLSerialData(data_1);
                }
            }
            catch
            {
            }
        }

        private static void SerialPort_DataReceived1(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                SerialPort sp = (SerialPort)sender;
                int count = sp.BytesToRead;
                if (count <= 0) return;
                byte[] data = new byte[count];
                sp.Read(data, 0, data.Length);
                if (all_data.Count > 300)
                {
                    all_data.RemoveRange(0, 150);
                }
                for (int i = 0; i < data.Length; i++)
                {
                    all_data.Add(data[i]);
                }
                string strDebug = UTools.ToHexs(data, " ");
                string str = $"seriralport recevice data:{strDebug}";
                CommServices.SendDebugData(str);
                SerialMCMessageProcess.ProcessSMLSerialData();
            }
            catch
            {
                if (all_data.Count > 0)
                {
                    all_data.RemoveAt(0);
                }
            }
        }
        #endregion
        #region IGTCPClient
        //public static bool StartIGTCPClient()
        //{
        //    string IpAddress = AppSettingsTools.GetContent("IGTCPServer", "IPAddress");
        //    string Port = AppSettingsTools.GetContent("IGTCPServer", "Port");
        //    if (string.IsNullOrEmpty(IpAddress))
        //    {
        //        return true;
        //    }           
        //    GlobalVariables.IGTCPClient = new IGTCPClient(IpAddress, ushort.Parse(Port));           
        //    bool result = GlobalVariables.IGTCPClient.Start();
        //    return result;
        //}
        public static bool StartIGTCPServer()
        {
            string IpAddress = GlobalVariables.IGTCPServerSetting.IPAddress;
            string Port = GlobalVariables.IGTCPServerSetting.Port;
            if (string.IsNullOrEmpty(IpAddress))
            {
                return true;
            }
            GlobalVariables.IGTCPServer = new IGTCPServer(IpAddress, ushort.Parse(Port));
            bool result = GlobalVariables.IGTCPServer.Start();
            return result;
        }

        public static bool StartMqttClient()
        {
            MqttService.Run();
            return true;
        }
        public static bool StartHeartBeat()
        {
            PanelDeviceInfoServices.startCheckHeartBeat();
            return true;
        }
        public static bool StartRunTask()
        {
            TaskServices.Run();
            return true;
        }
        public static bool StartSignalPoint()
        {
            SignalPointServices.startCheckSignalPoint();
            return true;
        }
        #endregion
        #region SerialPort

        private static void DSFSerialPort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(50);
            SerialPort sp = (SerialPort)sender;
            int count = sp.BytesToRead;
            if (count <= 0) return;
            byte[] data = new byte[count];
            sp.Read(data, 0, data.Length);
            string strDebug = UTools.ToHexs(data, " ");
            string str = $"DSF--seriralport recevice data:{strDebug}";
            CommServices.SendDebugData(str);
        }

        private static void SMLSerialPort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                Thread.Sleep(50);
                SerialPort sp = (SerialPort)sender;
                int count = sp.BytesToRead;
                if (count <= 0) return;
                byte[] data = new byte[count];
                sp.Read(data, 0, data.Length);
                string strDebug = UTools.ToHexs(data, " ");
                string str = $"SML--seriralport recevice data:{strDebug}";
                if (GlobalVariables.DebugSerialWebSocketServerSetting.PortName == GlobalVariables.SMLIGSerialPortSetting.PortName)
                {
                    CommServices.SerilSendDebugData(str);
                }
                CommServices.SendDebugData(str);
            }
            catch
            {

            }
        }

        #endregion


    }
}
