using IntelligentGateway.Model;
using IntelligentGateway.Tools;
using Newtonsoft.Json;
using System.Collections;
using IntelligentGateway.Model.Platform;
using IntelligentGateway.Data;
using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json.Linq;
using Microsoft.IdentityModel.Logging;
using Org.BouncyCastle.Bcpg;
using System.Collections.Specialized;
using System.Text;
using Org.BouncyCastle.Utilities;
namespace IntelligentGateway.Services
{
    public class IGTCPServerMessageProcess
    {
        static int HeaderLength = 8;
        static int OpenCount = 0;
        static int CloseCount = 0;
        //static byte OpenOutCount = AppSettingsHelper.Configuration["LogSave"] == null ? -7 : Convert.ToInt32(AppSettingsHelper.Configuration["LogSave"]) * -1;;
        //static byte CloseOutCount = 4;
        static SignalPointDA signalPointDA = new SignalPointDA();

        public static bool MessageUnPacket(byte[] data, ushort SNO)
        {
            var Item = GlobalVariables.DeviceList.Find(t => { if (t.SNO == SNO && t.StateIntervalTime >= 1) return true; else return false; });
            if (Item == null) return true;
            else if (Item.StateID == 2)
            {
                Item.StateID = 1;
                DeviceInfoDA deviceInfoDA = new DeviceInfoDA();
                deviceInfoDA.UpdateDeviceState1(SNO, 1);
            }
            try
            {
                if (data.Length <= 0) return true;
                if (data[0] != 0xA7) return true;
                if (data[3] == 0x03 && data[4] == 0x01)
                {
                    string deviceNO = BitConverter.ToUInt16(new byte[] { data[2], data[1] }, 0).ToString();
                    ushort datalength = BitConverter.ToUInt16(new byte[] { data[7], data[6] }, 0);
                    int carlinktotallength = data[8] + 1;
                    BitArray bits;
                    bool check = false;//检修
                    bool closedoor = true;
                    bool openfinished = false;
                    bool closefinished = false;
                    bool opendoor = false;//开门
                    bool up = false;//上行
                    bool down = false;//下行
                    bool fail = false;//故障
                    bool lockelevator = false;//锁梯
                    bool isolate = false;//独立
                    bool fire = false;//消防
                    bool stop = false;
                    bool control = false;//梯控
                    if (data[8] != 0)
                    {
                        byte[] carlink = new byte[data[8]];
                        Array.Copy(data, 9, carlink, 0, data[8]);
                        bits = new BitArray(carlink);//data[8]carlink长度;
                        opendoor = bits.Get(0);
                        if (opendoor)
                        {
                            Item.OpenCount++;
                            closedoor = false;
                            Item.CloseCount = 0;
                        }
                        else
                        {
                            Item.CloseCount++;
                            Item.OpenCount = 0;
                        }
                        if (Item.OpenCount >= GlobalVariables.DefineOpenDoorTime)
                        {
                            openfinished = true;
                        }
                        if (Item.CloseCount >= GlobalVariables.DefineCloseDoorTime)
                        {
                            closefinished = true;
                        }
                        bool bell = bits.Get(1);//警铃
                        bool driver = bits.Get(2);//司机
                        check = bits.Get(3);
                        control = bits.Get(4);

                        if (control != (Item.LiftMode == 1))
                        {
                            if (Item.LiftMode == 1 && GlobalVariables.ControlClears.Count > 0)
                            {
                                SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", Item.SNO);
                                EnableLiftControl(signalPoint, Item);
                            }
                            else
                            {
                                SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", Item.SNO);
                                DisableLiftControl(signalPoint, Item);
                            }
                        }
                    }
                    int halllinklength = data[HeaderLength + carlinktotallength];
                    if (halllinklength > 0)
                    {
                        byte[] hlink = new byte[halllinklength];
                        Array.Copy(data, 9 + carlinktotallength, hlink, 0, data[7 + carlinktotallength + 1]);
                        bits = new BitArray(hlink);//data[8]carlink长度;

                        up = bits.Get(0);
                        down = bits.Get(1);
                        fail = bits.Get(2);
                        lockelevator = bits.Get(3);
                        isolate = bits.Get(4);
                        fire = bits.Get(5);
                        stop = fail || lockelevator || check || fire;

                        if (halllinklength > 4)
                        {
                            byte[] card_data = new byte[8];
                            Array.Copy(hlink, 1, card_data, 0, 4);
                            long cardno = BitConverter.ToInt64(card_data, 0);
                            ProcessInfo(cardno.ToString(), Item.DeviceIP);
                        }
                    }
                    int glinklength = data[HeaderLength + carlinktotallength + halllinklength + 1];
                    int otherlength = data[HeaderLength + carlinktotallength + halllinklength + 1 + glinklength + 1];
                    char floorA = (char)0;
                    char floorB = (char)0;
                    int iFloor = 0;
                    if (otherlength > 0)
                    {
                        floorA = (char)data[HeaderLength + carlinktotallength + halllinklength + 1 + glinklength + 1 + 4];
                        floorB = (char)data[HeaderLength + carlinktotallength + halllinklength + 1 + glinklength + 1 + 5];
                        int floor = 0;
                        int.TryParse((floorA.ToString() + floorB.ToString()), out floor);
                        iFloor = floor;
                    }
                    WebSocketRequest request = new WebSocketRequest();
                    List<liftStatusRequest> lst = new List<liftStatusRequest>();
                    liftStatusRequest liftStatusRequest = new liftStatusRequest();
                    liftStatusRequest.deviceID = deviceNO;
                    liftStatusRequest.smaplingTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    liftStatusRequest.dFloor = iFloor.ToString();
                    if (GlobalVariables.SignalPointList != null)//是否显示楼层，还是物理楼层
                    {

                        var sitem = GlobalVariables.SignalPointList.Find(t => t.TypeID == 0 && t.ClassID == Item.SignClassID && t.DFloorID == iFloor.ToString());
                        if (sitem != null)
                        {
                            liftStatusRequest.pFloor = sitem.FloorID;
                        }
                    }
                    CEMSElevatorState elevatorState = new CEMSElevatorState();
                    elevatorState.SNO = SNO;
                    if (fail)
                    {
                        elevatorState.state = "0";
                    }
                    else if (up)
                    {
                        elevatorState.state = "2";
                    }
                    else if (down)
                    {
                        elevatorState.state = "3";
                    }
                    else
                    {
                        elevatorState.state = "1";
                    }
                    elevatorState.floor = iFloor.ToString().PadLeft(2, '0');
                    int state_device = GlobalVariables.ElevatorState.FindIndex(x => x.SNO == SNO);
                    if (state_device > -1)
                    {
                        GlobalVariables.ElevatorState[state_device] = elevatorState;
                    }
                    else
                    {
                        GlobalVariables.ElevatorState.Add(elevatorState);
                    }

                    liftStatusRequest.direction = stop ? 0 : up ? 1 : down ? 2 : 0;
                    liftStatusRequest.door = openfinished ? 3 : closefinished ? 2 : opendoor ? 1 : closedoor ? 0 : 4;
                    liftStatusRequest.fault = fail ? 1 : 0;
                    liftStatusRequest.oss = stop ? 1 : 0;
                    liftStatusRequest.control = control ? 1 : 0;
                    //liftStatusRequest.type = type;
                    lst.Add(liftStatusRequest);
                    request.req_id = UTools.GetCredNumber();
                    request.method = "liftStatus";
                    request.data = lst;
                    string result = JsonConvert.SerializeObject(request);
                    if (deviceNO == "1")
                    {
                        CommServices.SendDebugData("电梯状态：" + result);
                    }
                    byte[] sendData = System.Text.Encoding.UTF8.GetBytes(result);
                    bool success = GlobalVariables.IntelligentWebSocketClient.SendData(sendData);
                    if (success)
                    {
                        foreach (var t in GlobalVariables.TPWebSocketIntPtrs)
                        {
                            GlobalVariables.IntelligentWebSocketServer.SendData(t, sendData, sendData.Length);
                        }
#if DEBUG
                        CommServices.SendDebugData($"MessageUnPacket:电梯状态数据:{result}:{Item.LiftMode}");
                        //Console.WriteLine($"MessageUnPacket:电梯状态数据:{result}");
#endif
                        return true;
                    }
                    else
                    {
                        CommServices.SendDebugData("IGTCPServerMessageProcess:MessageUnPacket:send error:" + Tools.UTools.ToHexs(sendData));
                        return false;
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                return true;
#if DEBUG
                Log.Debug("MessageUnPacket:" + e.ToString());
                return true;
#endif
            }
        }

        public static string ProcessInfo(string cardno, string deviceip)
        {
            PersonInfoDA da = new PersonInfoDA();
            PersonInfo info = da.GetPersonInfoByCard(cardno);
            if (info == null)
            {
                return $"查不到{cardno}用户!";
            }
            if (info.personType == 1)//关闭梯控
            {
                string result = ProcessManagerInfo(deviceip);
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

            var device_item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.DeviceIP.Equals(deviceip)) return true;
                else return false;
            });
            if (device_item != null)
            {
                List<SignalPoint> lst = signDa.GetSignalPointListData(filter, device_item.SNO);
                if (lst == null || lst.Count <= 0) return $"{device_item.DeviceIP}:没有点位表{filter}";

                IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
            }

            return "";
        }

        public static string ProcessManagerInfo(string ipaddress)
        {
            var device_item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.DeviceIP.Equals(ipaddress)) return true;
                else return false;
            });
            if (device_item != null)
            {
                SignalPointDA signalPointDA = new SignalPointDA();
                SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", device_item.SNO);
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
                    return $"没有找到{device_item.DeviceID}绑定的CEMS";
                }
            }

            return "";
        }

        public static bool MessageUnPacket03(byte[] data, ushort SNO)
        {
            var Item = GlobalVariables.DeviceList.Find(t => { if (t.SNO == SNO) return true; else return false; });
            if (Item == null) return true;
            try
            {
                if (data.Length <= 0) return true;
                if (data[0] != 0xA7) return true;

                string deviceNO = BitConverter.ToUInt16(new byte[] { data[2], data[1] }, 0).ToString();
                ushort datalength = BitConverter.ToUInt16(new byte[] { data[7], data[6] }, 0);
                int carlinktotallength = data[8] + 1;
                BitArray bits;
                bool control = false;
                if (data[8] != 0)
                {
                    byte[] carlink = new byte[data[8]];
                    Array.Copy(data, 9, carlink, 0, data[8]);
                    bits = new BitArray(carlink);//data[8]carlink长度;                      
                    control = bits.Get(4);
#if DEBUG
                    CommServices.SendDebugData($"电梯梯控变化:{control}:{Item.LiftMode}");
                    //Console.WriteLine($"MessageUnPacket:电梯状态数据:{result}");
#endif
                    if (control != (Item.LiftMode == 1))
                    {
                        if (Item.LiftMode == 1)
                        {
                            SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", Item.SNO);
                            EnableLiftControl(signalPoint, Item);
                        }
                        else
                        {
                            SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", Item.SNO);
                            DisableLiftControl(signalPoint, Item);
                        }
                    }
                }
                return true;
            }
            catch (Exception e)
            {
#if DEBUG
                Log.Debug("MessageUnPacket03:" + e.ToString());
                return true;
#endif
                return true;
            }
        }

        public static bool ProcessOutCall(SignalPoint Data, string IPAddress = "")
        {
            bool success = true;
            if (string.IsNullOrEmpty(IPAddress))
            {
                List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
                foreach (var intptr in lstPtrs)
                {
                    try
                    {
                        string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                        var item = GlobalVariables.DeviceList.Find(t =>
                        {
                            if (t.DeviceIP.Equals(ipaddress)) return true;
                            else return false;
                        });
                        if (item != null)
                        {
                            byte[] data = new byte[13]
                            {
                             0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x0D,0x01,0x00,0x00,0x00
                            };
                            data[1] = item.ByteNO[1];
                            data[2] = item.ByteNO[0];
                            byte value = ConvertValue(Data.RecordValue);
                            data[10] = value;
                            if (Data.RSL == "hlink")
                            {
                                data[8] = 0x0D;
                            }
                            else if (Data.RSL == "clink")
                            {
                                data[8] = 0x0C;
                            }
                            else
                            {
                                data[8] = 0x0E;
                            }
                            byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                            byte[] crcValue = UTools.ComputeCrc16(crcByte);
                            if (crcValue.Length == 2)
                            {
                                data[11] = crcValue[1];
                                data[12] = crcValue[0];
                            }
                            string cmd = UTools.ToHexs(data);
                            CommServices.SendDebugData("外呼数据：" + cmd);
                            success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
                        }
                    }
                    catch
                    {
                        return true;
                    }
                }
            }
            else
            {
                var item = GlobalVariables.DeviceList.Find(t =>
                {
                    if (t.DeviceIP.Equals(IPAddress)) return true;
                    else return false;
                });
                if (item != null)
                {
                    byte[] data = new byte[13]
                    {
                             0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x0D,0x01,0x00,0x00,0x00
                    };
                    data[1] = item.ByteNO[1];
                    data[2] = item.ByteNO[0];
                    byte value = ConvertValue(Data.RecordValue);
                    data[10] = value;
                    if (Data.RSL == "hlink")
                    {
                        data[8] = 0x0D;
                    }
                    else if (Data.RSL == "clink")
                    {
                        data[8] = 0x0C;
                    }
                    else
                    {
                        data[8] = 0x0E;
                    }
                    byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                    byte[] crcValue = UTools.ComputeCrc16(crcByte);
                    if (crcValue.Length == 2)
                    {
                        data[11] = crcValue[1];
                        data[12] = crcValue[0];
                    }

                    success &= GlobalVariables.IGTCPServer.SendData(IPAddress, data);
#if DEBUG
                    CommServices.SendDebugData($"单个设备:{IPAddress}外呼:{UTools.ToHexs(data)}");
#endif
                }
            }
            return success;
        }
        public static bool ProcessInCallMultiFloor(List<SignalPoint> Data, int Type, string IPAddress)
        {
            bool success = true;
            if (string.IsNullOrEmpty(IPAddress))
            {
                List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
                foreach (var intptr in lstPtrs)
                {
                    string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                    var item = GlobalVariables.DeviceList.Find(t =>
                    {
                        if (t.DeviceIP.Equals(ipaddress)) return true;
                        else return false;
                    });
                    if (item != null)
                    {
                        if (Type == 2)//点亮，脉冲
                        {
                            byte[] crcdata = new byte[10 + Data.Count * 2];
                            byte[] data = new byte[12 + Data.Count * 2];
                            crcdata[0] = 0xA7;
                            crcdata[1] = item.ByteNO[1];
                            crcdata[2] = item.ByteNO[0];
                            crcdata[3] = 0x10;
                            crcdata[4] = 0x01;
                            crcdata[5] = 0x00;
                            crcdata[6] = 0x00;
                            crcdata[7] = BitConverter.GetBytes(Data.Count * 2 + 2)[0];

                            if (Data[0].RSL == "hlink")
                            {
                                crcdata[8] = 0x0D;
                            }
                            else if (Data[0].RSL == "clink")
                            {
                                crcdata[8] = 0x0C;
                            }
                            else
                            {
                                crcdata[8] = 0x0E;
                            }
                            crcdata[9] = BitConverter.GetBytes(Data.Count * 2)[0];
                            for (int i = 0; i < Data.Count; i++)
                            {
                                byte value = ConvertValue(Data[i].RecordValue);
                                byte authvalue = ConvertValue(Data[i].AuthorizeValue);
                                crcdata[10 + i * 2] = value;
                                crcdata[11 + i * 2] = authvalue;
                            }
                            byte[] crcValue = UTools.ComputeCrc16(crcdata);
                            if (crcValue.Length == 2)
                            {
                                Array.Copy(crcdata, 0, data, 0, 10 + Data.Count * 2);
                                data[10 + Data.Count * 2] = crcValue[1];
                                data[11 + Data.Count * 2] = crcValue[0];
                            }
                            string cmd = UTools.ToHexs(data);
                            success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
#if DEBUG
                            CommServices.SendDebugData($"多个设备:{ipaddress}点亮:{UTools.ToHexs(data)}");
#endif
                        }
                        else//授权，置位
                        {
                            byte[] crcdata = new byte[10 + Data.Count];
                            byte[] data = new byte[12 + Data.Count];
                            crcdata[0] = 0xA7;
                            crcdata[1] = item.ByteNO[1];
                            crcdata[2] = item.ByteNO[0];
                            crcdata[3] = 0x10;
                            crcdata[4] = 0x01;
                            crcdata[5] = 0x00;
                            crcdata[6] = 0x00;
                            crcdata[7] = BitConverter.GetBytes(Data.Count + 2)[0];
                            if (Data[0].RSL == "hlink")
                            {
                                crcdata[8] = 0x05;
                            }
                            else if (Data[0].RSL == "clink")
                            {
                                crcdata[8] = 0x04;
                            }
                            else
                            {
                                crcdata[8] = 0x06;
                            }
                            crcdata[9] = BitConverter.GetBytes(Data.Count)[0];
                            for (int i = 0; i < Data.Count; i++)
                            {
                                byte authvalue = ConvertValue(Data[i].AuthorizeValue);
                                crcdata[10 + i] = authvalue;
                            }
                            byte[] crcValue = UTools.ComputeCrc16(crcdata);
                            if (crcValue.Length == 2)
                            {
                                Array.Copy(crcdata, 0, data, 0, 10 + Data.Count);
                                data[10 + Data.Count] = crcValue[1];
                                data[11 + Data.Count] = crcValue[0];
                            }
                            success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
#if DEBUG
                            CommServices.SendDebugData($"多个设备授权:{UTools.ToHexs(data)}");
#endif
                            if (success)
                            {
                                foreach (var point in Data)
                                {
                                    SignalPointClear pointClear = new SignalPointClear();
                                    pointClear.deviceid = item.SNO;
                                    pointClear.deviceip = item.DeviceIP;
                                    pointClear.FloorID = point.FloorID;
                                    pointClear.AuthorizeValue = point.AuthorizeValue;
                                    pointClear.ClearTime = DateTime.Now;
                                    //pointClear.AuthorizeType = AuthorizeType;
                                    pointClear.RSL = point.RSL;
                                    lock (GlobalVariables.SignalPointClearLock)
                                    {
                                        GlobalVariables.SignalPointClearList.RemoveAll(t =>
                                        {
                                            if (t.deviceid == pointClear.deviceid && t.FloorID == pointClear.FloorID) return true;
                                            else return false;
                                        });
                                        GlobalVariables.SignalPointClearList.Add(pointClear);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                var item = GlobalVariables.DeviceList.Find(t =>
                {
                    if (t.DeviceIP.Equals(IPAddress)) return true;
                    else return false;
                });
                if (item != null)
                {
                    if (Type == 2)//点亮，脉冲
                    {
                        byte[] crcdata = new byte[10 + Data.Count * 2];
                        byte[] data = new byte[12 + Data.Count * 2];
                        crcdata[0] = 0xA7;
                        crcdata[1] = item.ByteNO[1];
                        crcdata[2] = item.ByteNO[0];
                        crcdata[3] = 0x10;
                        crcdata[4] = 0x01;
                        crcdata[5] = 0x00;
                        crcdata[6] = 0x00;
                        crcdata[7] = BitConverter.GetBytes(Data.Count * 2 + 2)[0];

                        if (Data[0].RSL == "hlink")
                        {
                            crcdata[8] = 0x0D;
                        }
                        else if (Data[0].RSL == "clink")
                        {
                            crcdata[8] = 0x0C;
                        }
                        else
                        {
                            crcdata[8] = 0x0E;
                        }
                        crcdata[9] = BitConverter.GetBytes(Data.Count * 2)[0];
                        for (int i = 0; i < Data.Count; i++)
                        {
                            byte value = ConvertValue(Data[i].RecordValue);
                            byte authvalue = ConvertValue(Data[i].AuthorizeValue);
                            crcdata[10 + i * 2] = value;
                            crcdata[11 + i * 2] = authvalue;
                        }
                        byte[] crcValue = UTools.ComputeCrc16(crcdata);
                        if (crcValue.Length == 2)
                        {
                            Array.Copy(crcdata, 0, data, 0, 10 + Data.Count * 2);
                            data[10 + Data.Count * 2] = crcValue[1];
                            data[11 + Data.Count * 2] = crcValue[0];
                        }
                        success = GlobalVariables.IGTCPServer.SendData(IPAddress, data);
#if DEBUG
                        CommServices.SendDebugData($"单个{IPAddress}点亮:{UTools.ToHexs(data)}结果:{success}");
#endif
                    }
                    else//授权，置位
                    {
                        byte[] crcdata = new byte[10 + Data.Count];
                        byte[] data = new byte[12 + Data.Count];
                        crcdata[0] = 0xA7;
                        crcdata[1] = item.ByteNO[1];
                        crcdata[2] = item.ByteNO[0];
                        crcdata[3] = 0x10;
                        crcdata[4] = 0x01;
                        crcdata[5] = 0x00;
                        crcdata[6] = 0x00;
                        crcdata[7] = BitConverter.GetBytes(Data.Count + 2)[0];
                        if (Data[0].RSL == "hlink")
                        {
                            crcdata[8] = 0x05;
                        }
                        else if (Data[0].RSL == "clink")
                        {
                            crcdata[8] = 0x04;
                        }
                        else
                        {
                            crcdata[8] = 0x06;
                        }
                        crcdata[9] = BitConverter.GetBytes(Data.Count)[0];
                        for (int i = 0; i < Data.Count; i++)
                        {
                            byte authvalue = ConvertValue(Data[i].AuthorizeValue);
                            crcdata[10 + i] = authvalue;
                        }
                        byte[] crcValue = UTools.ComputeCrc16(crcdata);
                        if (crcValue.Length == 2)
                        {
                            Array.Copy(crcdata, 0, data, 0, 10 + Data.Count);
                            data[10 + Data.Count] = crcValue[1];
                            data[11 + Data.Count] = crcValue[0];
                        }
                        success &= GlobalVariables.IGTCPServer.SendData(IPAddress, data);
#if DEBUG
                        CommServices.SendDebugData($"单个{IPAddress}授权:{UTools.ToHexs(data)}");
#endif
                        if (success)
                        {
                            foreach (var point in Data)
                            {
                                SignalPointClear pointClear = new SignalPointClear();
                                pointClear.deviceid = item.SNO;
                                pointClear.deviceip = item.DeviceIP;
                                pointClear.FloorID = point.FloorID;
                                pointClear.AuthorizeValue = point.AuthorizeValue;
                                pointClear.ClearTime = DateTime.Now;
                                //pointClear.AuthorizeType = AuthorizeType;
                                pointClear.RSL = point.RSL;
                                lock (GlobalVariables.SignalPointClearLock)
                                {
                                    GlobalVariables.SignalPointClearList.RemoveAll(t =>
                                    {
                                        if (t.deviceid == pointClear.deviceid && t.FloorID == pointClear.FloorID) return true;
                                        else return false;
                                    });
                                    GlobalVariables.SignalPointClearList.Add(pointClear);
                                }
                            }
                        }
                    }
                }

            }
            return success;
        }
        public static bool ProcessKeepOpenDoor(SignalPoint Data, SubDeviceInfo item)
        {
            bool success = true;
            if (item != null)
            {
                byte[] data = new byte[13]
                {
                       0xA7, 0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x04,0x01,0x20,0x43,0x03
                 };
                data[1] = item.ByteNO[1];
                data[2] = item.ByteNO[0];
                if (Data.RSL == "hlink")
                {
                    data[8] = 0x05;
                }
                else if (Data.RSL == "clink")
                {
                    data[8] = 0x04;
                }
                else
                {
                    data[8] = 0x06;
                }
                byte value = ConvertValue(Data.RecordValue);
                data[9] = 0x01;
                data[10] = value;
                byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                byte[] crcValue = UTools.ComputeCrc16(crcByte);
                if (crcValue.Length == 2)
                {
                    data[11] = crcValue[1];
                    data[12] = crcValue[0];
                }
                success &= GlobalVariables.IGTCPServer.SendData(item.DeviceIP, data);
            }
            // }
            return success;
        }
        public static bool ProcessCancelOpenDoor(SignalPoint Data, SubDeviceInfo item)
        {
            bool success = true;
            if (item != null)
            {
                byte[] data = new byte[13]
                {
                        0xA7, 0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x08,0x01,0x20,0x83,0x03
                };
                data[1] = item.ByteNO[1];
                data[2] = item.ByteNO[0];
                if (Data.RSL == "hlink")
                {
                    data[8] = 0x09;
                }
                else if (Data.RSL == "clink")
                {
                    data[8] = 0x08;
                }
                else
                {
                    data[8] = 0x0A;
                }
                byte value = ConvertValue(Data.RecordValue);
                data[9] = 0x01;
                data[10] = value;
                byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                byte[] crcValue = UTools.ComputeCrc16(crcByte);
                if (crcValue.Length == 2)
                {
                    data[11] = crcValue[1];
                    data[12] = crcValue[0];
                }
                success &= GlobalVariables.IGTCPServer.SendData(item.DeviceIP, data);
            }
            return success;
        }
        public static bool EnableLiftControl(SignalPoint Data, SubDeviceInfo item)
        {
            bool success = true;
#if DEBUG
            Log.Debug($"EnableLiftControl:信号点:{JsonConvert.SerializeObject(Data)}:{JsonConvert.SerializeObject(item)}");
#endif
            try
            {
                // List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
                // foreach (var intptr in lstPtrs)
                //  {
                //     string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                //     if (ip == ipaddress)
                {
                    //  var item = GlobalVariables.DeviceList.Find(t =>
                    //  {
                    //      if (t.DeviceIP.Equals(ipaddress)) return true;
                    //     else return false;
                    // });
                    if (item != null && Data != null)
                    {
                        item.LiftMode = 1;
                        byte[] data = new byte[13]
                         {
                             0xA7, 0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x04,0x01,0x20,0x43,0x03
                               };
                        data[1] = item.ByteNO[1];
                        data[2] = item.ByteNO[0];
                        if (Data.RSL == "hlink")
                        {
                            data[8] = 0x05;
                        }
                        else if (Data.RSL == "clink")
                        {
                            data[8] = 0x04;
                        }
                        else
                        {
                            data[8] = 0x06;
                        }
                        byte value = ConvertValue(Data.RecordValue);
                        data[10] = value;
                        byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                        byte[] crcValue = UTools.ComputeCrc16(crcByte);
                        if (crcValue.Length == 2)
                        {
                            data[11] = crcValue[1];
                            data[12] = crcValue[0];
                        }
                        success &= GlobalVariables.IGTCPServer.SendData(item.DeviceIP, data);
                    }
                }
            }
            catch
            {

            }
            // }
            return success;
        }
        public static bool DisableLiftControl(SignalPoint Data, SubDeviceInfo item)
        {
            bool success = true;

            try
            {
#if DEBUG
                Log.Debug($"DisableLiftControl:信号点:{JsonConvert.SerializeObject(Data)}:{JsonConvert.SerializeObject(item)}");
#endif
                if (Data != null)
                {
                    if (item != null)
                    {
                        item.LiftMode = 0;
                        byte[] data = new byte[13]
                        {
                             0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x08,0x01,0x20,0x43,0x03
                         };
                        data[1] = item.ByteNO[1];
                        data[2] = item.ByteNO[0];
                        if (Data.RSL == "hlink")
                        {
                            data[8] = 0x09;
                        }
                        else if (Data.RSL == "clink")
                        {
                            data[8] = 0x08;
                        }
                        else
                        {
                            data[8] = 0x0A;
                        }
                        byte value = ConvertValue(Data.RecordValue);
                        data[10] = value;
                        byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                        byte[] crcValue = UTools.ComputeCrc16(crcByte);
                        if (crcValue.Length == 2)
                        {
                            data[11] = crcValue[1];
                            data[12] = crcValue[0];
                        }
                        success &= GlobalVariables.IGTCPServer.SendData(item.DeviceIP, data);
                    }
                }
                //List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
                // foreach (var intptr in lstPtrs)
                //  {
                //  string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                //  if (ip == ipaddress)
                //  {
                //      var item = GlobalVariables.DeviceList.Find(t =>
                //       {
                //          if (t.DeviceIP.Equals(ipaddress)) return true;
                //          else return false;
                //       });

                //}
                // }
            }
            catch
            {

            }
            return success;
        }
        /*************************************************************/
        public static bool ProcessInCall(SignalPoint Data)
        {
            bool success = true;
            List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            foreach (var intptr in lstPtrs)
            {
                string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                var item = GlobalVariables.DeviceList.Find(t =>
                {
                    if (t.DeviceIP.Equals(ipaddress)) return true;
                    else return false;
                });
                if (item != null)
                {
                    byte[] data = new byte[14]
                {
                    0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x0C,0x02,0x20,0xA0,0xB0,0xE9
                };
                    data[1] = item.ByteNO[1];
                    data[2] = item.ByteNO[0];
                    byte value = ConvertValue(Data.RecordValue);
                    byte authvalue = ConvertValue(Data.AuthorizeValue);
                    if (Data.RSL == "hlink")
                    {
                        data[8] = 0x0D;
                    }
                    else if (Data.RSL == "clink")
                    {
                        data[8] = 0x0C;
                    }
                    else
                    {
                        data[8] = 0x0E;
                    }
                    data[9] = 0x02;
                    data[10] = value;
                    data[11] = authvalue;
                    byte[] crcByte = new byte[12] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10],data[11] };
                    byte[] crcValue = UTools.ComputeCrc16(crcByte);
                    if (crcValue.Length == 2)
                    {
                        data[11] = crcValue[1];
                        data[12] = crcValue[0];
                    }
                    success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
                }
            }
            return success;
        }
        public static bool SmartProcessOutCall(SignalPoint Data, string ip)
        {
            bool success = true;
            List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            foreach (var intptr in lstPtrs)
            {
                try
                {
                    string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                    if (ip == ipaddress)
                    {
                        var item = GlobalVariables.DeviceList.Find(t =>
                        {
                            if (t.DeviceIP.Equals(ipaddress)) return true;
                            else return false;
                        });
                        if (item != null)
                        {
                            byte[] data = new byte[13]
                            {
                    0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x0D,0x01,0x00,0x00,0x00
                            };
                            data[1] = item.ByteNO[1];
                            data[2] = item.ByteNO[0];
                            byte value = ConvertValue(Data.RecordValue);
                            data[10] = value;
                            if (Data.RSL == "hlink")
                            {
                                data[8] = 0x0D;
                            }
                            else if (Data.RSL == "clink")
                            {
                                data[8] = 0x0C;
                            }
                            else
                            {
                                data[8] = 0x0E;
                            }
                            byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                            byte[] crcValue = UTools.ComputeCrc16(crcByte);
                            if (crcValue.Length == 2)
                            {
                                data[11] = crcValue[1];
                                data[12] = crcValue[0];
                            }
                            success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
                        }
                    }
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug($"SmartProcessOutCall:" + e.ToString());
#endif
                    return true;
                }
            }
            return success;
        }
        public static bool SmartInCallMultiFloor(List<SignalPoint> Data, int type, string ip, int AuthorizeType)
        {
            bool success = true;
            List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();

            foreach (var intptr in lstPtrs)
            {
                string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);

                if (ip == ipaddress)
                {
                    var item = GlobalVariables.DeviceList.Find(t =>
                    {
                        if (t.DeviceIP.Equals(ipaddress)) return true;
                        else return false;
                    });
                    if (item != null)
                    {
                        if (type == 2)//点亮，脉冲
                        {
                            byte[] crcdata = new byte[10 + Data.Count * 2];
                            byte[] data = new byte[12 + Data.Count * 2];
                            crcdata[0] = 0xA7;
                            crcdata[1] = item.ByteNO[1];
                            crcdata[2] = item.ByteNO[0];
                            crcdata[3] = 0x10;
                            crcdata[4] = 0x01;
                            crcdata[5] = 0x00;
                            crcdata[6] = 0x00;
                            crcdata[7] = BitConverter.GetBytes(Data.Count * 2 + 2)[0];

                            if (Data[0].RSL == "hlink")
                            {
                                crcdata[8] = 0x0D;
                            }
                            else if (Data[0].RSL == "clink")
                            {
                                crcdata[8] = 0x0C;
                            }
                            else
                            {
                                crcdata[8] = 0x0E;
                            }
                            crcdata[9] = BitConverter.GetBytes(Data.Count * 2)[0];
                            for (int i = 0; i < Data.Count; i++)
                            {
                                byte value = ConvertValue(Data[i].RecordValue);
                                byte authvalue = ConvertValue(Data[i].AuthorizeValue);
                                crcdata[10 + i * 2] = value;
                                crcdata[11 + i * 2] = authvalue;
                            }
                            byte[] crcValue = UTools.ComputeCrc16(crcdata);
                            if (crcValue.Length == 2)
                            {
                                Array.Copy(crcdata, 0, data, 0, 10 + Data.Count * 2);
                                data[10 + Data.Count * 2] = crcValue[1];
                                data[11 + Data.Count * 2] = crcValue[0];
                            }
                            string cmd = UTools.ToHexs(data);
                            success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
                        }
                        else//授权，置位
                        {
                            byte[] crcdata = new byte[10 + Data.Count];
                            byte[] data = new byte[12 + Data.Count];
                            crcdata[0] = 0xA7;
                            crcdata[1] = item.ByteNO[1];
                            crcdata[2] = item.ByteNO[0];
                            crcdata[3] = 0x10;
                            crcdata[4] = 0x01;
                            crcdata[5] = 0x00;
                            crcdata[6] = 0x00;
                            crcdata[7] = BitConverter.GetBytes(Data.Count + 2)[0];
                            if (Data[0].RSL == "hlink")
                            {
                                crcdata[8] = 0x05;
                            }
                            else if (Data[0].RSL == "clink")
                            {
                                crcdata[8] = 0x04;
                            }
                            else
                            {
                                crcdata[8] = 0x06;
                            }
                            crcdata[9] = BitConverter.GetBytes(Data.Count)[0];
                            for (int i = 0; i < Data.Count; i++)
                            {
                                byte authvalue = ConvertValue(Data[i].AuthorizeValue);
                                crcdata[10 + i] = authvalue;
                            }
                            byte[] crcValue = UTools.ComputeCrc16(crcdata);
                            if (crcValue.Length == 2)
                            {
                                Array.Copy(crcdata, 0, data, 0, 10 + Data.Count);
                                data[10 + Data.Count] = crcValue[1];
                                data[11 + Data.Count] = crcValue[0];
                            }
                            success &= GlobalVariables.IGTCPServer.SendData(intptr, data);
                            if (success)
                            {
                                foreach (var point in Data)
                                {
                                    SignalPointClear pointClear = new SignalPointClear();
                                    pointClear.deviceid = item.SNO;
                                    pointClear.deviceip = item.DeviceIP;
                                    pointClear.FloorID = point.FloorID;
                                    pointClear.AuthorizeValue = point.AuthorizeValue;
                                    pointClear.ClearTime = DateTime.Now;
                                    pointClear.AuthorizeType = AuthorizeType;
                                    pointClear.RSL = point.RSL;
                                    lock (GlobalVariables.SignalPointClearLock)
                                    {
                                        var pointitem = GlobalVariables.SignalPointClearList.Find(t =>
                                        {
                                            if (t.deviceid == pointClear.deviceid && t.FloorID == pointClear.FloorID) return true;
                                            else return false;
                                        });
                                        if (pointitem != null)
                                        {
                                            GlobalVariables.SignalPointClearList.Remove(pointitem);
                                        }
                                        GlobalVariables.SignalPointClearList.Add(pointClear);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return success;
        }
        public static bool EnableLiftControl(SignalPoint Data, string ip)
        {
            bool success = true;
            // List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            //  foreach (var intptr in lstPtrs)
            //     {
            // string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
            // if (ip == ipaddress)
            // {
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.DeviceIP.Equals(ip)) return true;
                else return false;
            });
            if (item != null)
            {
                item.LiftMode = 1;
                byte[] data = new byte[13]
                {
                        0xA7, 0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x04,0x01,0x20,0x43,0x03
                };
                data[1] = item.ByteNO[1];
                data[2] = item.ByteNO[0];
                if (Data.RSL == "hlink")
                {
                    data[8] = 0x05;
                }
                else if (Data.RSL == "clink")
                {
                    data[8] = 0x04;
                }
                else
                {
                    data[8] = 0x06;
                }
                byte value = ConvertValue(Data.RecordValue);
                data[10] = value;
                byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                byte[] crcValue = UTools.ComputeCrc16(crcByte);
                if (crcValue.Length == 2)
                {
                    data[11] = crcValue[1];
                    data[12] = crcValue[0];
                }
                success &= GlobalVariables.IGTCPServer.SendData(ip, data);
                //}
                //}
            }
            return success;
        }
        public static bool SmartEnableLiftControl(int SNO)
        {
            SignalPointDA signalPointDA = new SignalPointDA();
            SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", SNO);
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.SNO == SNO) return true;
                else return false;
            });
            if (item != null)
            {
                return EnableLiftControl(signalPoint, item.DeviceIP);
            }
            else
            {
                return false;
            }
        }
        public static bool DisableLiftControl(SignalPoint Data, string ip)
        {
            bool success = true;
            //List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            //foreach (var intptr in lstPtrs)
            //{
            //    string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
            //    if (ip == ipaddress)
            //    {
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.DeviceIP.Equals(ip)) return true;
                else return false;
            });
            if (item != null)
            {
                byte[] data = new byte[13]
            {
                    0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x08,0x01,0x20,0x43,0x03
            };
                data[1] = item.ByteNO[1];
                data[2] = item.ByteNO[0];
                if (Data.RSL == "hlink")
                {
                    data[8] = 0x09;
                }
                else if (Data.RSL == "clink")
                {
                    data[8] = 0x08;
                }
                else
                {
                    data[8] = 0x0A;
                }
                byte value = ConvertValue(Data.RecordValue);
                data[10] = value;
                byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                byte[] crcValue = UTools.ComputeCrc16(crcByte);
                if (crcValue.Length == 2)
                {
                    data[11] = crcValue[1];
                    data[12] = crcValue[0];
                }
                success &= GlobalVariables.IGTCPServer.SendData(ip, data);
                //  }
                // }
            }

            return success;
        }

        public static bool FXDisableLiftControl(SignalPoint Data)
        {
            bool success = true;
            List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            foreach (var intptr in lstPtrs)
            {
                string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                var item = GlobalVariables.DeviceList.Find(t =>
                {
                    if (t.DeviceIP.Equals(ipaddress)) return true;
                    else return false;
                });
                if (item != null)
                {
                    byte[] data = new byte[13]
                {
                    0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x08,0x01,0x20,0x43,0x03
                };
                    data[1] = item.ByteNO[1];
                    data[2] = item.ByteNO[0];
                    if (Data.RSL == "hlink")
                    {
                        data[8] = 0x09;
                    }
                    else if (Data.RSL == "clink")
                    {
                        data[8] = 0x08;
                    }
                    else
                    {
                        data[8] = 0x0A;
                    }
                    byte value = ConvertValue(Data.RecordValue);
                    data[10] = value;
                    byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                    byte[] crcValue = UTools.ComputeCrc16(crcByte);
                    if (crcValue.Length == 2)
                    {
                        data[11] = crcValue[1];
                        data[12] = crcValue[0];
                    }
                    success &= GlobalVariables.IGTCPServer.SendData(ipaddress, data);

                }
            }

            return success;
        }
        public static bool SmartDisableLiftControl(int SNO)
        {
            SignalPointDA signalPointDA = new SignalPointDA();
            SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", SNO);
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.SNO == SNO) return true;
                else return false;
            });
            if (item != null)
            {
                return DisableLiftControl(signalPoint, item.DeviceIP);
            }
            else
            {
                return true;
            }


        }
        public static bool ProcessPointClear(SignalPointClear signalPoint)
        {
            bool success = true;
            //   List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            // foreach (var intptr in lstPtrs)
            //  {
            //    string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
            //    if (signalPoint.deviceip == ipaddress)
            //      {
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.DeviceIP.Equals(signalPoint.deviceip)) return true;
                else return false;
            });
            if (item != null)
            {
                byte[] data = new byte[13]
                 {
                             0xA7,0x00,0x01,0x10,0x01,0x00,0x00,0x03,0x0D,0x01,0x00,0x00,0x00
                 };
                data[1] = item.ByteNO[1];
                data[2] = item.ByteNO[0];
                byte value = ConvertValue(signalPoint.AuthorizeValue);
                data[10] = value;
                if (signalPoint.RSL == "hlink")
                {
                    data[8] = 0x09;
                }
                else if (signalPoint.RSL == "clink")
                {
                    data[8] = 0x08;
                }
                else
                {
                    data[8] = 0x0A;
                }
                byte[] crcByte = new byte[11] { data[0], data[1], data[2], data[3],
                                            data[4], data[5], data[6], data[7],
                                            data[8], data[9], data[10] };
                byte[] crcValue = UTools.ComputeCrc16(crcByte);
                if (crcValue.Length == 2)
                {
                    data[11] = crcValue[1];
                    data[12] = crcValue[0];
                }

#if DEBUG
                string cmd = UTools.ToHexs(data);
                CommServices.SendDebugData($"清除授权信号data:{cmd}");
#endif

                success &= GlobalVariables.IGTCPServer.SendData(item.DeviceIP, data);
            }
            // }
            //  }
            return success;
        }
        public static byte ConvertValue(string Value)
        {
            string[] str = Value.Split(',');
            if (str.Length != 2) { return 0; }
            byte addressByte = (byte)(byte.Parse(str[0]) << 2);
            byte addressBit = (byte)(byte.Parse(str[1]) - 1);
            byte newValue = (byte)((addressByte) + addressBit);
            return newValue;

        }

        public static bool QRCodeProcess(byte[] data, string ipaddress)
        {
            try
            {
                if (data[0] == 0x00 && data[1] == 0x8B && data[2] == 0x00 && data[3] == 0x00 && data[4] == 0x00 && data[5] == 0x1B && data.Length == 47)
                {
                    string str_data = UTools.ToHexs(data, "");
                    string start = string.Format("{0}-{1}-{2} {3}:{4}:{5}", str_data.Substring(66, 4), str_data.Substring(70, 2), str_data.Substring(72, 2), str_data.Substring(74, 2), str_data.Substring(76, 2), str_data.Substring(78, 2));
                    string end = string.Format("{0}-{1}-{2} {3}:{4}:{5}", str_data.Substring(80, 4), str_data.Substring(84, 2), str_data.Substring(86, 2), str_data.Substring(88, 2), str_data.Substring(90, 2), str_data.Substring(92, 2));
                    DateTime dt_start = Convert.ToDateTime(start);
                    DateTime dt_end = Convert.ToDateTime(end);
                    CommServices.SendDebugData($"二维码开始时间:{start}二维码结束时间:{end}当前时间:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");

                    if (DateTime.Now >= dt_start && DateTime.Now <= dt_end)
                    {
                        int ladder_id = data[6];
                        byte[] front_data = new byte[10];
                        Array.Copy(data, 13, front_data, 0, 10);
                        byte[] back_data = new byte[10];
                        Array.Copy(data, 23, back_data, 0, 10);

                        string frontfloor = FaceDataProcess(front_data);//前门物理楼层
                        string backfloor = FaceDataProcess(back_data);//后门物理楼层

                        CommServices.SendDebugData($"二维码前门点亮:{frontfloor}二维码后门点亮:{backfloor}");
                        SignalPointDA signalPointDA = new SignalPointDA();
                        List<SignalPoint> signalPoints = new List<SignalPoint>();
                        if (!string.IsNullOrEmpty(frontfloor))
                        {
                            List<SignalPoint> front_point = signalPointDA.GetSignalPFloorPointListData(0, frontfloor, ladder_id.ToString());
                            if (front_point != null && front_point.Count > 0)
                            {
                                signalPoints.AddRange(front_point);
                            }
                        }

                        if (!string.IsNullOrEmpty(backfloor))
                        {
                            List<SignalPoint> back_point = signalPointDA.GetSignalPFloorPointListData(3, backfloor, ladder_id.ToString());
                            if (back_point != null && back_point.Count > 0)
                            {
                                signalPoints.AddRange(back_point);
                            }
                        }

                        var item = GlobalVariables.DeviceList.Find(t => { if (t.SNO == ladder_id) return true; else return false; });
                        if (item != null)
                            ProcessInCallMultiFloor(signalPoints, 2, item.DeviceIP);
                        return true;
                    }
                    else
                    {
                        CommServices.SendDebugData($"二维码不在时间范围内");
                        return false;
                    }
                    
                }
                else
                {
                    int ladder_id = data[6];

                    if (data[9] == 0x37)
                    {
                        int qx_data = data[14];
                        string qx_str = Convert.ToString(qx_data, 2).PadLeft(8, '0');
                        bool qx_value = qx_str.Substring(7, 1) == "1" ? true : false;

                        if (ladder_id == 0)
                        {
                            foreach (var item in GlobalVariables.DeviceList)
                            {
                                if (qx_value)
                                {
                                    SignalPointDA signalPointDA = new SignalPointDA();
                                    SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", item.SNO);
                                    var item1 = GlobalVariables.DeviceList.Find(t =>
                                    {
                                        if (t.SNO == item.SNO && t.LiftMode == 1) return true;
                                        else return false;
                                    });
                                    if (item1 != null)
                                    {
                                        bool success = DisableLiftControl(signalPoint, item1.DeviceIP);
                                        if (success)
                                        {
                                            lock (GlobalVariables.EnableControlLock)
                                            {
                                                ControlClear controlClear = new ControlClear();
                                                controlClear.signalPoint = signalPoint;
                                                controlClear.subDevice = item1;
                                                controlClear.ClearTime = DateTime.Now;
                                                controlClear.ClearType = 0;
                                                GlobalVariables.ControlClears.Add(controlClear);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                else  //是否取消，看后期，最好做到入口统一，不需要在这里去开启梯控
                                {
                                    SignalPointDA signalPointDA = new SignalPointDA();
                                    SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", item.SNO);
                                    var item1 = GlobalVariables.DeviceList.Find(t =>
                                    {
                                        if (t.SNO == item.SNO) return true;
                                        else return false;
                                    });
                                    if (item1 != null)
                                    {
                                        bool success = EnableLiftControl(signalPoint, item1.DeviceIP);
                                        if (success)
                                        {
                                            lock (GlobalVariables.EnableControlLock)
                                            {
                                                ControlClear controlClear = new ControlClear();
                                                controlClear.signalPoint = signalPoint;
                                                controlClear.subDevice = item1;
                                                controlClear.ClearTime = DateTime.Now;
                                                controlClear.ClearType = 1;
                                                GlobalVariables.ControlClears.Add(controlClear);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                Task.Delay(200).Wait();
                            }
                            return true;
                        }
                        else
                        {
                            if (qx_value)
                            {

                                SignalPointDA signalPointDA = new SignalPointDA();
                                SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", ladder_id);
                                var item = GlobalVariables.DeviceList.Find(t =>
                                {
                                    if (t.SNO == ladder_id && t.LiftMode == 1) return true;
                                    else return false;
                                });
                                if (item != null)
                                {
                                    bool success = DisableLiftControl(signalPoint, item.DeviceIP);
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
                                    return false;
                                }
                                return true;
                            }
                            else //是否取消，看后期，最好做到入口统一，不需要在这里去开启梯控
                            {
                                SignalPointDA signalPointDA = new SignalPointDA();
                                SignalPoint signalPoint = signalPointDA.GetSignalPointData("梯控控制", ladder_id);
                                var item = GlobalVariables.DeviceList.Find(t =>
                                {
                                    if (t.SNO == ladder_id) return true;
                                    else return false;
                                });
                                if (item != null)
                                {
                                    bool success = EnableLiftControl(signalPoint, item.DeviceIP);
                                    if (success)
                                    {
                                        lock (GlobalVariables.EnableControlLock)
                                        {
                                            ControlClear controlClear = new ControlClear();
                                            controlClear.signalPoint = signalPoint;
                                            controlClear.subDevice = item;
                                            controlClear.ClearTime = DateTime.Now;
                                            controlClear.ClearType = 1;
                                            GlobalVariables.ControlClears.Add(controlClear);
                                        }
                                    }
                                }
                                else
                                {
                                    return true;
                                }
                            }
                            return true;
                        }
                    }
                    else
                    {
                        byte[] front_data = new byte[10];
                        Array.Copy(data, 13, front_data, 0, 10);
                        byte[] back_data = new byte[10];
                        Array.Copy(data, 23, back_data, 0, 10);

                        string frontfloor = FaceDataProcess(front_data);//前门物理楼层
                        string backfloor = FaceDataProcess(back_data);//后门物理楼层
                        int type = 0;//
                        if (data[9] == 0x0F)//授权
                        {
                            type = 1;
                        }
                        else if (data[9] == 0x19)//点亮
                        {
                            type = 2;
                        }
                        SignalPointDA signalPointDA = new SignalPointDA();
                        List<SignalPoint> signalPoints = new List<SignalPoint>();
                        if (!string.IsNullOrEmpty(frontfloor))
                        {
                            List<SignalPoint> front_point = signalPointDA.GetSignalPFloorPointListData(0, frontfloor, ladder_id.ToString());
                            if (front_point != null && front_point.Count > 0)
                            {
                                signalPoints.AddRange(front_point);
                            }
                        }
                        if (!string.IsNullOrEmpty(backfloor))
                        {
                            List<SignalPoint> back_point = signalPointDA.GetSignalPFloorPointListData(3, backfloor, ladder_id.ToString());
                            if (back_point != null && back_point.Count > 0)
                            {
                                signalPoints.AddRange(back_point);
                            }
                        }

                        if (ladder_id == 0)
                        {
                            foreach (var item in GlobalVariables.DeviceList)
                            {
                                ProcessInCallMultiFloor(signalPoints, type, item.DeviceIP);
                                //SendInbound(signalPoints, type, item.SNO);
                                Task.Delay(200).Wait();
                            }
                        }
                        else
                        {
                            var item = GlobalVariables.DeviceList.Find(t => { if (t.SNO == ladder_id) return true; else return false; });
                            if (item != null)
                                ProcessInCallMultiFloor(signalPoints, type, item.DeviceIP);
                            // SendInbound(signalPoints, type, ladder_id);
                        }
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
#if DEBUG
                Log.Debug("处理二维码出错!" + e.ToString());
#endif
                return false;
            }
        }
        //public static bool Wait(int second)
        //{
        //    try
        //    {
        //        DateTime startTime = DateTime.Now;
        //        while (true)
        //        {
        //            TimeSpan secondSpan = new TimeSpan(DateTime.Now.Ticks - startTime.Ticks);
        //            if (secondSpan.TotalMilliseconds > second)
        //            {
        //                break;
        //            }
        //        }
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        public static bool SendInbound(List<SignalPoint> list, int IsAuthorize, int DeviceId)
        {
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.SNO == DeviceId) return true;
                else return false;
            });
            if (item != null)
            {
                return IGTCPServerMessageProcess.SmartInCallMultiFloor(list, IsAuthorize, item.DeviceIP, 1);
            }
            else
            {
                return true;
            }
        }
        #region 人脸数据解析
        public static string FaceDataProcess(byte[] bytes)
        {
            byte[] data_byte = new byte[bytes.Length];
            for (int n = 0; n < bytes.Length; n++)
            {
                if (n % 2 == 0)
                {
                    data_byte[8 - n] = bytes[n];
                }
                else
                {
                    data_byte[10 - n] = bytes[n];
                }
            }

            string add_string = string.Join("", data_byte.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
            string floor_data = GetPhysicalFloor(add_string);
            return floor_data;
        }

        public static string GetPhysicalFloor(string data)
        {
            string decimalValue = string.Empty;
            for (int i = 0; i < data.Length; i++)
            {
                if (data.Substring(data.Length - 1 - i, 1) == "1")
                {
                    decimalValue += (i + 1).ToString() + ",";
                }
            }
            if (!string.IsNullOrEmpty(decimalValue))
            {
                decimalValue = decimalValue.Substring(0, decimalValue.Length - 1);
            }
            return decimalValue;
        }
        #endregion
    }
}
