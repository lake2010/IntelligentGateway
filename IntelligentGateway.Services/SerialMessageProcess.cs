using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Tools;
using Newtonsoft.Json;
using NLog.Filters;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IntelligentGateway.Services
{
    public class SerialMCMessageProcess
    {
        static SignalPointDA signalPointDA = new SignalPointDA();
        public static bool ProcessSerialData(byte[] tdata)
        {
            byte[] data;
            if (tdata.Length == 27) //待现场调试，"AAAAA"数据再前还是在后。
            {
                data = new byte[22];
                if (tdata[0] == 'A')
                    Array.Copy(tdata, 5, data, 0, 22);
                else
                    Array.Copy(tdata, 0, data, 0, 22);
            }
            else
            {
                data = tdata;
            }
            if (data.Length != 22) return false;
            if (data[0] != 0x02 && data[21] != 0x03) return false;
            if (data[1] == 0x61 && data[2] == 0x64) //开锁联动,电梯召唤
            {
                byte[] bytes = ParseData(data);
                //TODO 发送数据CEMS
                int fromv = BitConverter.ToInt32(new byte[] { bytes[3], bytes[2], bytes[1], bytes[0] });
                int tov = BitConverter.ToInt32(new byte[] { bytes[7], bytes[6], bytes[5], bytes[4] });
                if (fromv != -1)
                {
                    SetOutSideOutCallData(fromv); //门口机外呼
                    Thread.Sleep(1000);
                    SetInCallData(tov);  //授权内呼
                }
                else
                {
                    SetInSideOutCallData(tov, 2);//室内机电梯召唤下行出门
                }
                //  SetInCallData(inv);
            }
            else if (data[1] == 0x61 && data[2] == 0x63)//互访
            {
                byte[] bytes = ParseData(data);
                int fromv = BitConverter.ToInt32(new byte[] { bytes[3], bytes[2], bytes[1], bytes[0] });
                int tov = BitConverter.ToInt32(new byte[] { bytes[7], bytes[6], bytes[5], bytes[4] });
                int iFrom = int.Parse(fromv.ToString().Substring(fromv.ToString().Length - 4, 2));
                int iTo = int.Parse(tov.ToString().Substring(tov.ToString().Length - 4, 2));
                if (iFrom > iTo)
                    SetInSideOutCallData(fromv, 2);
                else SetInSideOutCallData(fromv, 1);
                Thread.Sleep(1000);
                SetInCallData(tov);
            }
            return true;
        }

        public static bool ProcessSMLSerialData()
        {
            byte[] data = new byte[22];

            for (int i = 0; i < IntelligentGatewayServices.all_data.Count; i++)
            {
                if (i + 22 <= IntelligentGatewayServices.all_data.Count)
                {
                    if (IntelligentGatewayServices.all_data[i] == 0x02 && IntelligentGatewayServices.all_data[i + 21] == 0x03)
                    {
                        for (int k = 0; k < 22; k++)
                        {
                            data[k] = IntelligentGatewayServices.all_data[i + k];
                        }
                        IntelligentGatewayServices.all_data.RemoveRange(0, 22 + i);
                        break;
                    }
                }
            }
            if (data[1] == 0x61 && data[2] == 0x64) //开锁联动,电梯召唤
            {
                byte[] bytes = ParseData(data);
                //TODO 发送数据CEMS
                int fromv = BitConverter.ToInt32(new byte[] { bytes[3], bytes[2], bytes[1], bytes[0] });
                int tov = BitConverter.ToInt32(new byte[] { bytes[7], bytes[6], bytes[5], bytes[4] });
                string tov_data = tov.ToString().PadLeft(8, '0');
                string roomid = tov_data.Substring(tov_data.Length - 2, 2);//室内机房间号
                string buidingID = tov_data.Substring(tov_data.Length - 6, 2);//室内机楼栋号
                string unitID = tov_data.Substring(tov_data.Length - 8, 2);//室内机单元号
                if (GlobalVariables.CheckBuild == 1)
                {
                    if (GlobalVariables.BuildId != buidingID || GlobalVariables.UnitId != unitID)
                    {
                        CommServices.SendDebugData($"楼层单元配置不一致,当前配置楼栋：{GlobalVariables.BuildId}，单元：{GlobalVariables.UnitId},实际解析楼栋：{buidingID}，单元：{unitID}");
                        return false;
                    }
                }
                //string roomid = tov.ToString().Substring(tov.ToString().Length - 2, 2);//房间号
                //string buidingID = tov.ToString().Substring(tov.ToString().Length - 6, 2);//单元号
                //string unitID = tov.ToString().Substring(tov.ToString().Length - 2, 2);//房间号
                CommServices.SendDebugData("房间号" + roomid);
                int index = GlobalVariables.RoomId.Split(',').ToList().FindIndex(x => x == roomid);
                if (index > -1)
                {

                }
                if (roomid == GlobalVariables.RoomId)
                {
                    if (fromv != -1)
                    {
                        CommServices.SendDebugData("开锁联动");
                        //开锁联动（访客）
                        int iTo = int.Parse(tov.ToString().Substring(tov.ToString().Length - 4, 2));//目的楼层
                        int Data = fromv - 100000000;
                        string strData = Data.ToString().PadLeft(8, '0');//门口机信息
                        int no = int.Parse(strData.Substring(strData.Length - 1, 1));//门口机最后两位
                        int floorID = ConvertFloorID(no);//门口机所在楼层

                        //门口机外呼上行
                        CommServices.SendDebugData("开锁联动（访客）:起始楼层" + floorID.ToString() + ",目的楼层" + iTo.ToString());
                        //SMLOutCallData(2, floorID.ToString().PadLeft(2, '0'));
                        SMLTargetFloorCallData(2, floorID.ToString().PadLeft(2, '0'), iTo.ToString().PadLeft(2, '0'));
                    }
                    else
                    {
                        CommServices.SendDebugData("电梯召唤");
                        //电梯召唤
                        //室内机外呼下行
                        int floorID = int.Parse(tov_data.Substring(tov_data.Length - 4, 2));
                        CommServices.SendDebugData("电梯召唤:起始楼层" + floorID.ToString());
                        SMLOutCallData(1, floorID.ToString().PadLeft(2, '0'));
                    }
                }
            }
            else if (data[1] == 0x61 && data[2] == 0x63)//互访
            {
                CommServices.SendDebugData("楼层互访");
                byte[] bytes = ParseData(data);
                int fromv = BitConverter.ToInt32(new byte[] { bytes[3], bytes[2], bytes[1], bytes[0] });
                int tov = BitConverter.ToInt32(new byte[] { bytes[7], bytes[6], bytes[5], bytes[4] });
                string from_data = fromv.ToString().PadLeft(8, '0');
                string buidingID = from_data.Substring(from_data.Length - 6, 2);//室内机单元号
                string unitID = from_data.Substring(from_data.Length - 8, 2);//室内机房间号
                string room = from_data.Substring(from_data.Length - 2, 2);//房间号
                CommServices.SendDebugData("房间号" + room);
                if (room == GlobalVariables.RoomId)
                {
                    int iTo = int.Parse(tov.ToString().Substring(tov.ToString().Length - 4, 2));//目的楼层
                    int iFrom = int.Parse(fromv.ToString().Substring(fromv.ToString().Length - 4, 2));//起始楼层
                    CommServices.SendDebugData("互访:起始楼层" + iFrom.ToString() + "目的楼层：" + iTo.ToString());
                    if (iFrom < iTo)
                    {
                        //外呼上行
                        CommServices.SendDebugData("互访:外呼上行" + iFrom.ToString() + ",目的楼层：" + iTo.ToString());
                        //SMLOutCallData(2, iFrom.ToString().PadLeft(2, '0'));
                        SMLTargetFloorCallData(2, iFrom.ToString().PadLeft(2, '0'), iTo.ToString().PadLeft(2, '0'));
                    }
                    else
                    {
                        //外呼下行
                        CommServices.SendDebugData("互访:外呼下行" + iFrom.ToString() + ",目的楼层：" + iTo.ToString());
                        //SMLOutCallData(1, iFrom.ToString().PadLeft(2, '0'));
                        SMLTargetFloorCallData(1, iFrom.ToString().PadLeft(2, '0'), iTo.ToString().PadLeft(2, '0'));
                    }
                }
            }
            return true;
        }

        public static bool ProcessSMLSerialData(byte[] data)
        {
            if (data[1] == 0x61 && data[2] == 0x64) //开锁联动,电梯召唤
            {
                byte[] bytes = ParseData(data);
                //TODO 发送数据CEMS
                int fromv = BitConverter.ToInt32(new byte[] { bytes[3], bytes[2], bytes[1], bytes[0] });
                int tov = BitConverter.ToInt32(new byte[] { bytes[7], bytes[6], bytes[5], bytes[4] });
                string tov_data = tov.ToString().PadLeft(8, '0');
                string roomid = tov_data.Substring(tov_data.Length - 2, 2);//室内机房间号
                string buidingID = tov_data.Substring(tov_data.Length - 6, 2);//室内机楼栋号
                string unitID = tov_data.Substring(tov_data.Length - 8, 2);//室内机单元号
                if (GlobalVariables.CheckBuild == 1)
                {
                    if (GlobalVariables.BuildId != buidingID || GlobalVariables.UnitId != unitID)
                    {
                        CommServices.SendDebugData($"楼层单元配置不一致,当前配置楼栋：{GlobalVariables.BuildId}，单元：{GlobalVariables.UnitId},实际解析楼栋：{buidingID}，单元：{unitID}");
                        return false;
                    }
                }
                //string roomid = tov.ToString().Substring(tov.ToString().Length - 2, 2);//房间号
                //string buidingID = tov.ToString().Substring(tov.ToString().Length - 6, 2);//单元号
                //string unitID = tov.ToString().Substring(tov.ToString().Length - 2, 2);//房间号
                CommServices.SendDebugData("房间号" + roomid);
                int index = GlobalVariables.RoomId.Split(',').ToList().FindIndex(x => x == roomid);
                if (index > -1)
                {
                    //}

                    //if (roomid == GlobalVariables.RoomId)
                    //{
                    if (fromv != -1)
                    {
                        CommServices.SendDebugData("开锁联动");
                        //开锁联动（访客）
                        int iTo = int.Parse(tov.ToString().Substring(tov.ToString().Length - 4, 2));//目的楼层
                        int Data = fromv - 100000000;
                        string strData = Data.ToString().PadLeft(8, '0');//门口机信息
                        int no = int.Parse(strData.Substring(strData.Length - 1, 1));//门口机最后两位
                        int floorID = ConvertFloorID(no);//门口机所在楼层

                        //门口机外呼上行
                        CommServices.SendDebugData("开锁联动（访客）:起始楼层" + floorID.ToString() + ",目的楼层" + iTo.ToString());
                        //SMLOutCallData(2, floorID.ToString().PadLeft(2, '0'));
                        SMLTargetFloorCallData(2, floorID.ToString().PadLeft(2, '0'), iTo.ToString().PadLeft(2, '0'));
                    }
                    else
                    {
                        CommServices.SendDebugData("电梯召唤");
                        //电梯召唤
                        //室内机外呼下行
                        int floorID = int.Parse(tov_data.Substring(tov_data.Length - 4, 2));
                        CommServices.SendDebugData("电梯召唤:起始楼层" + floorID.ToString());
                        SMLOutCallData(1, floorID.ToString().PadLeft(2, '0'));
                    }
                }
            }
            else if (data[1] == 0x61 && data[2] == 0x63)//互访
            {
                CommServices.SendDebugData("楼层互访");
                byte[] bytes = ParseData(data);
                int fromv = BitConverter.ToInt32(new byte[] { bytes[3], bytes[2], bytes[1], bytes[0] });
                int tov = BitConverter.ToInt32(new byte[] { bytes[7], bytes[6], bytes[5], bytes[4] });
                string from_data = fromv.ToString().PadLeft(8, '0');
                string buidingID = from_data.Substring(from_data.Length - 6, 2);//室内机单元号
                string unitID = from_data.Substring(from_data.Length - 8, 2);//室内机房间号
                string room = from_data.Substring(from_data.Length - 2, 2);//房间号
                if (GlobalVariables.CheckBuild == 1)
                {
                    if (GlobalVariables.BuildId != buidingID || GlobalVariables.UnitId != unitID)
                    {
                        CommServices.SendDebugData($"楼层单元配置不一致,当前配置楼栋：{GlobalVariables.BuildId}，单元：{GlobalVariables.UnitId},实际解析楼栋：{buidingID}，单元：{unitID}");
                        return false;
                    }
                }
                CommServices.SendDebugData("房间号" + room);
                int index = GlobalVariables.RoomId.Split(',').ToList().FindIndex(x => x == room);
                if (index > -1)
                {
                    //}
                    //if (room == GlobalVariables.RoomId)
                    //{
                    int iTo = int.Parse(tov.ToString().Substring(tov.ToString().Length - 4, 2));//目的楼层
                    int iFrom = int.Parse(fromv.ToString().Substring(fromv.ToString().Length - 4, 2));//起始楼层
                    CommServices.SendDebugData("互访:起始楼层" + iFrom.ToString() + "目的楼层：" + iTo.ToString());
                    if (iFrom < iTo)
                    {
                        //外呼上行
                        CommServices.SendDebugData("互访:外呼上行" + iFrom.ToString() + ",目的楼层：" + iTo.ToString());
                        //SMLOutCallData(2, iFrom.ToString().PadLeft(2, '0'));
                        SMLTargetFloorCallData(2, iFrom.ToString().PadLeft(2, '0'), iTo.ToString().PadLeft(2, '0'));
                    }
                    else
                    {
                        //外呼下行
                        CommServices.SendDebugData("互访:外呼下行" + iFrom.ToString() + ",目的楼层：" + iTo.ToString());
                        //SMLOutCallData(1, iFrom.ToString().PadLeft(2, '0'));
                        SMLTargetFloorCallData(1, iFrom.ToString().PadLeft(2, '0'), iTo.ToString().PadLeft(2, '0'));
                    }
                }
            }
            return true;
        }

        public static byte McCheckSum(string data)
        {
            try
            {
                int sum = data.Split(' ').Select(i => Convert.ToInt32(i, 16)).Sum();
                byte modifiedChecksum = (byte)(~sum + 1);
                return modifiedChecksum;
            }
            catch
            {
                return 0x00;
            }

        }

        //SML外呼
        public static bool SMLOutCallData(int type, string floor)
        {
            try
            {
                Random random = new Random();
                int number = random.Next(int.MaxValue);
                byte[] num_byte = BitConverter.GetBytes(number);
                byte[] bytes = new byte[20];
                bytes[0] = 0x55;
                bytes[1] = 0x17;
                bytes[2] = 0x10;
                bytes[3] = (byte)type;//01下行，02上行
                bytes[4] = 0x00;
                bytes[5] = (byte)GlobalVariables.OutWaitTime;
                bytes[6] = 0x08;
                byte[] bytes_dev = System.Text.Encoding.UTF8.GetBytes(GlobalVariables.IGSerialPortSetting.DeviceId);
                bytes[7] = bytes_dev[0];
                bytes[8] = bytes_dev[1];
                bytes[9] = bytes_dev[2];
                bytes[10] = bytes_dev[3];
                bytes[11] = num_byte[0];
                bytes[12] = num_byte[1];
                bytes[13] = num_byte[2];
                bytes[14] = num_byte[3];
                byte[] asciiBytes = Encoding.ASCII.GetBytes(floor);
                bytes[15] = asciiBytes[0];
                bytes[16] = asciiBytes[1];
                bytes[17] = 0x01;
                bytes[18] = 0x00;
                int code = CheckSum(UTools.ToHexs(bytes));
                bytes[19] = (byte)code;
                string data = UTools.ToHexs(bytes);
                CommServices.SendDebugData("SML发送外呼数据:" + data);
                //mqtt发送
                // MqttSendToSML(data);
                SerialSendToSML(data);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //SML目的选层召梯
        public static bool SMLTargetFloorCallData(int type, string floor, string target)
        {
            try
            {
                Random random = new Random();
                int number = random.Next(int.MaxValue);
                byte[] num_byte = BitConverter.GetBytes(number);
                byte[] bytes = new byte[23];
                bytes[0] = 0x55;
                bytes[1] = 0x27;
                bytes[2] = 0x13;
                bytes[3] = (byte)type;//01下行，02上行
                bytes[4] = 0x00;
                bytes[5] = (byte)GlobalVariables.OutWaitTime;
                bytes[6] = 0x08;
                byte[] bytes_dev = System.Text.Encoding.UTF8.GetBytes(GlobalVariables.IGSerialPortSetting.DeviceId);
                bytes[7] = bytes_dev[0];
                bytes[8] = bytes_dev[1];
                bytes[9] = bytes_dev[2];
                bytes[10] = bytes_dev[3];
                bytes[11] = num_byte[0];
                bytes[12] = num_byte[1];
                bytes[13] = num_byte[2];
                bytes[14] = num_byte[3];
                byte[] asciiBytes = Encoding.ASCII.GetBytes(floor);
                bytes[15] = asciiBytes[0];
                bytes[16] = asciiBytes[1];
                bytes[17] = 0x01;
                bytes[18] = 0x00;
                byte[] asciiBytes_tar = Encoding.ASCII.GetBytes(target);
                bytes[19] = asciiBytes_tar[0];
                bytes[20] = asciiBytes_tar[1];
                bytes[21] = 0x01;
                int code = CheckSum(UTools.ToHexs(bytes));
                bytes[22] = (byte)code;
                string data = UTools.ToHexs(bytes);
                CommServices.SendDebugData("SML发送目的选层数据:" + data);
                //mqtt发送
                //MqttSendToSML(data);
                SerialSendToSML(data);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool MqttSendToSML(string data)
        {
            try
            {
                CancellationToken cancellationToken = new CancellationToken();
                GlobalVariables.mqttClient.PublishAsync(new MQTTnet.MqttApplicationMessage()
                {
                    Payload = UTF8Encoding.UTF8.GetBytes(data.Replace(",", "")),
                    QualityOfServiceLevel = 0,
                    Topic = "to/adapter/command",
                    Retain = true
                }, cancellationToken).ConfigureAwait(false);
                return true;
            }
            catch (Exception ex)
            {
                CommServices.SendDebugData("Mqtt--SML发送数据:" + ex.ToString());
                return false;
            }
        }

        public static bool SerialSendToSML(string data)
        {
            try
            {
                byte[] bytes = UTools.HexStringToByteArray(data.Replace(",", ""));
                GlobalVariables.SMLSerialPortServer.SerialPort.Write(bytes, 0, bytes.Length);
                return true;
            }
            catch (Exception ex)
            {
                CommServices.SendDebugData("串口--SML发送数据异常:" + ex.ToString());
                return false;
            }
        }

        public static int CheckSum(string data)
        {
            int sum = data.Split(',').Select(i => Convert.ToInt32(i, 16)).Sum();
            int mod = sum % 256;
            return mod;
        }
        private static byte[] ParseData(byte[] data)
        {
            byte[] buffer = new byte[8];
            int index = 0;
            for (int i = 3; i <= 10; i += 2)
            {
                char a = Convert.ToChar(Convert.ToByte(data[i].ToString()));
                char b = Convert.ToChar(Convert.ToByte(data[i + 1].ToString()));
                string str = string.Concat(a, b);
                buffer[index] = Convert.ToByte(str, 16);
                index++;
            }
            for (int i = 11; i <= 18; i += 2)
            {
                char a = Convert.ToChar(Convert.ToByte(data[i].ToString()));
                char b = Convert.ToChar(Convert.ToByte(data[i + 1].ToString()));
                string str = string.Concat(a, b);
                buffer[index] = Convert.ToByte(str, 16);
                index++;
            }
            return buffer;
        }

        private static byte[] SMLParseData(byte[] data)
        {
            byte[] buffer = new byte[9];
            int index = 0;
            for (int i = 1; i <= 18; i += 2)
            {
                char a = Convert.ToChar(Convert.ToByte(data[i].ToString()));
                char b = Convert.ToChar(Convert.ToByte(data[i + 1].ToString()));
                string str = string.Concat(a, b);
                buffer[index] = Convert.ToByte(str, 16);
                index++;
            }

            return buffer;
        }
        private static bool SetOutSideOutCallData(int Data)//门口机外呼
        {
            Data = Data - 100000000;
            string strData = Data.ToString().PadLeft(8, '0');
            int buidingID = int.Parse(strData.Substring(0, 2));
            int unitID = int.Parse(strData.Substring(2, 2));
            int no = int.Parse(strData.Substring(4, 4));
            int floorID = ConvertFloorID(no);
            SignalPoint point = signalPointDA.GetSignalPointData(floorID, 1, 1);
#if DEBUG
            CommServices.SendDebugData($"SetOutSideOutCallData:外呼调用数据{strData},楼栋:{buidingID},单元{unitID},设备编号:{no},楼层{floorID},signalPoint:{JsonConvert.SerializeObject(point)}");
#endif
            if (point != null)
            {
                IGTCPServerMessageProcess.ProcessOutCall(point);
            }
            return true;
        }
        private static bool SetInSideOutCallData(int Data, int TypeID, bool DFloor = false)//室内机外呼
        {
            string strData = Data.ToString().PadLeft(8, '0');
            int buidingID = int.Parse(strData.Substring(0, 2));
            int unitID = int.Parse(strData.Substring(2, 2));
            int floorID = int.Parse(strData.Substring(4, 2));
            //int floorID = ConvertFloorID(no);
            SignalPoint point = signalPointDA.GetSignalPointData(floorID, TypeID, 1);
#if DEBUG
            CommServices.SendDebugData($"SetInSideOutCallData:内呼数据{strData},楼栋:{buidingID},单元{unitID},,楼层{floorID},signalPoint:{JsonConvert.SerializeObject(point)}");
#endif
            if (point != null)
            {
                IGTCPServerMessageProcess.ProcessOutCall(point);
            }
            return true;
        }
        private static bool SetInCallData(int Data)
        {
            string strData = Data.ToString();
            int buidingID = 0;
            int unitID = 0;
            int FloorID = 0;
            int InNO = 0;
            if (strData.Length == 7)
            {
                buidingID = int.Parse(strData.Substring(0, 1));
                unitID = int.Parse(strData.Substring(1, 2));
                FloorID = int.Parse(strData.Substring(3, 2));
                InNO = int.Parse(strData.Substring(5, 2));
            }
            else
            {
                buidingID = int.Parse(strData.Substring(0, 2));
                unitID = int.Parse(strData.Substring(2, 2));
                FloorID = int.Parse(strData.Substring(4, 2));
                InNO = int.Parse(strData.Substring(6, 2));
            }
            SignalPoint point = signalPointDA.GetSignalPointData(FloorID, 0, 1);//显示楼层.
#if DEBUG
            CommServices.SendDebugData($"SetInCallData:内呼数据{strData},楼栋:{buidingID},单元{unitID},设备编号:{InNO},楼层{FloorID},signalPoint:{JsonConvert.SerializeObject(point)}");
#endif
            if (point != null)
            {
                IGTCPServerMessageProcess.ProcessInCallMultiFloor(new List<SignalPoint> { point }, 1, "");
            }
            return true;
        }
        private static int ConvertFloorID(int NO)
        {
            if (NO >= 10)
            {
                if (NO == 11) return 1;
                else
                {
                    return -((NO - 10) - 1);
                }
            }
            else
            {
                if (NO == 1) return 1;
                else
                {
                    return -NO + 1;
                }
            }
        }

        public static bool FXProcessSerialData(byte[] tdata)
        {
            byte[] data;
            string cardno = string.Empty;
            FXProcessInfo(cardno);
            return true;
        }

        public static bool FXModbusProcessSerialData(byte[] tdata)
        {
            List<ThirdParty> list = new List<ThirdParty>();
            int deviceid = 0;
            for (int i = 0; i < tdata.Length; i++)
            {
                if (i < tdata.Length - 1 && tdata[i + 1] == 0x10)
                {
                    if (tdata.Length < i + 7)
                    {
                        return false;
                    }
                    deviceid = tdata[i];
                    int data_num = tdata[i + 6] + 7;
                    if (i + data_num + 2 > tdata.Length)
                    {
                        return false;
                    }
                    byte[] bytes = new byte[data_num];
                    for (int k = 0; k < data_num; k++)
                    {
                        bytes[k] = tdata[i + k];
                    }
                    byte[] crc = UTools.Crc18(bytes);
                    if (crc[0] == tdata[data_num + 1] && crc[1] == tdata[data_num])
                    {
                        list = FXModbusProcess(bytes);

                        if (deviceid > 0)
                        {
                            FXModbusProcessInfo(deviceid, list);
                        }
                    }
                }
            }

            return true;
        }

        public static List<ThirdParty> FXModbusProcess(byte[] bytes)
        {
            List<ThirdParty> list = new List<ThirdParty>();
            try
            {
                byte[] add_start = new byte[2];
                add_start[0] = bytes[2];
                add_start[1] = bytes[3];
                int add_start_int = UTools.ByteToInt(add_start);//第一个寄存器地址
                byte[] add_length = new byte[2];
                add_length[0] = bytes[4];
                add_length[1] = bytes[5];
                int add_length_int = UTools.ByteToInt(add_length);//寄存器数量

                int remainder;
                Math.DivRem(add_start_int, 5, out remainder);

                byte[] alldata;
                if (remainder > 0)//判断寄存器是否从第一个开始
                {
                    alldata = new byte[add_length_int * 2 + remainder * 2];
                    for (int m = 0; m < add_length_int + remainder; m++)
                    {
                        if (m < remainder)
                        {
                            alldata[m * 2] = 0x00;
                            alldata[m * 2 + 1] = 0x00;
                        }
                        else
                        {
                            alldata[m * 2] = bytes[(m - 1) * 2 + 8];
                            alldata[m * 2 + 1] = bytes[(m - 1) * 2 + 7];
                        }
                    }
                }
                else
                {
                    alldata = new byte[add_length_int * 2];
                    for (int m = 0; m < add_length_int; m++)
                    {
                        alldata[m * 2] = bytes[m * 2 + 8];
                        alldata[m * 2 + 1] = bytes[m * 2 + 7];
                    }
                }

                BitArray bits = new BitArray(alldata);
                string qm_nh_sq = string.Empty;
                string hm_nh_sq = string.Empty;
                string qm_nh_dl = string.Empty;
                string hm_nh_dl = string.Empty;
                string qm_wh_sx = string.Empty;
                string qm_wh_xx = string.Empty;
                string hm_wh_sx = string.Empty;
                string hm_wh_xx = string.Empty;
                for (int nn = 0; nn < bits.Length; nn++)
                {
                    int remainder_1;
                    Math.DivRem(nn, 16, out remainder_1);
                    if (nn > 15 && remainder_1 == 0)
                    {
                        add_start_int++;
                    }
                    if (add_start_int == 55 && remainder_1 == 0)
                    {
                        bool qx = bits.Get(nn);
                        if (qx)
                        {
                            ThirdParty thirdParty = new ThirdParty();
                            thirdParty.ControlType = 2;
                            list.Add(thirdParty);
                        }
                        //else
                        //{
                        //    ThirdParty thirdParty = new ThirdParty();
                        //    thirdParty.ControlType = 4;
                        //    list.Add(thirdParty);
                        //}

                    }
                    else if (add_start_int == 56 && remainder_1 == 0)
                    {
                        bool tk = bits.Get(nn);
                        if (tk)
                        {
                            ThirdParty thirdParty = new ThirdParty();
                            thirdParty.ControlType = 3;
                            list.Add(thirdParty);
                        }
                        else
                        {
                            ThirdParty thirdParty = new ThirdParty();
                            thirdParty.ControlType = 5;
                            list.Add(thirdParty);
                        }
                    }
                    else
                    {
                        bool kk = bits.Get(nn);
                        if (kk)
                        {
                            int floor;
                            Math.DivRem(nn, 80, out floor);
                            if (add_start_int > 14 && add_start_int < 20)//前门内呼授权
                            {
                                qm_nh_sq += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 19 && add_start_int < 25)//后门内呼授权
                            {
                                hm_nh_sq += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 24 && add_start_int < 30)//前门内呼点亮
                            {
                                qm_nh_dl += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 29 && add_start_int < 35)//后门内呼点亮
                            {
                                hm_nh_dl += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 34 && add_start_int < 40)//前门外呼上行
                            {
                                qm_wh_sx += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 39 && add_start_int < 45)//前门外呼下行
                            {
                                qm_wh_xx += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 44 && add_start_int < 50)//后门外呼上行
                            {
                                hm_wh_sx += (floor + 1).ToString() + ",";
                            }
                            else if (add_start_int > 49 && add_start_int < 55)//后门外呼下行
                            {
                                hm_wh_xx += (floor + 1).ToString() + ",";
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(qm_nh_sq))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = qm_nh_sq.Substring(0, qm_nh_sq.Length - 1);
                    thirdParty.SignType = 0;
                    thirdParty.ControlType = 6;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(hm_nh_sq))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = hm_nh_sq.Substring(0, hm_nh_sq.Length - 1);
                    thirdParty.SignType = 3;
                    thirdParty.ControlType = 6;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(qm_nh_dl))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = qm_nh_dl.Substring(0, qm_nh_dl.Length - 1);
                    thirdParty.SignType = 0;
                    thirdParty.ControlType = 0;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(hm_nh_dl))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = hm_nh_dl.Substring(0, hm_nh_dl.Length - 1);
                    thirdParty.SignType = 3;
                    thirdParty.ControlType = 0;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(qm_wh_sx))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = qm_wh_sx.Substring(0, qm_wh_sx.Length - 1);
                    thirdParty.SignType = 1;
                    thirdParty.ControlType = 1;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(qm_wh_xx))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = qm_wh_xx.Substring(0, qm_wh_xx.Length - 1);
                    thirdParty.SignType = 2;
                    thirdParty.ControlType = 1;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(hm_wh_sx))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = hm_wh_sx.Substring(0, hm_wh_sx.Length - 1);
                    thirdParty.SignType = 4;
                    thirdParty.ControlType = 1;
                    list.Add(thirdParty);
                }
                if (!string.IsNullOrEmpty(hm_wh_xx))
                {
                    ThirdParty thirdParty = new ThirdParty();
                    thirdParty.floor = hm_wh_xx.Substring(0, hm_wh_xx.Length - 1);
                    thirdParty.SignType = 5;
                    thirdParty.ControlType = 1;
                    list.Add(thirdParty);
                }
            }
            catch
            {

            }
            return list;
        }

        public static string FXProcessInfo(string cardno)
        {
            PersonInfoDA da = new PersonInfoDA();
            Model.Platform.PersonInfo info = da.GetPersonInfoByCard(cardno);
            if (info == null)
            {
                return $"查不到{cardno}用户!";
            }
            if (info.personType == 1)//关闭梯控
            {
                string result = FXProcessManagerInfo();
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

            List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            foreach (var intptr in lstPtrs)
            {
                string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
                var device_item = GlobalVariables.DeviceList.Find(t =>
                {
                    if (t.DeviceIP.Equals(ipaddress)) return true;
                    else return false;
                });
                if (device_item != null)
                {
                    List<SignalPoint> lst = signDa.GetSignalPointListData(filter, device_item.SNO);
                    if (lst == null || lst.Count <= 0) return $"{device_item.DeviceIP}:没有点位表{filter}";
                    if (lst.Count == 1)
                    {
                        IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 2, lst[0].DeviceIP);
                    }
                    else
                    {
                        IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
                    }
                }
            }

            return "";
        }

        public static string FXModbusProcessInfo(int deviceid, List<ThirdParty> list)
        {
            foreach (var item in list)
            {
                try
                {
                    if (item.ControlType == 4 || item.ControlType == 5)//取消梯控或者取消开放
                    {
                        CommServices.SendDebugData("方星第三方协议，取消梯控或者取消开放权限:" + JsonConvert.SerializeObject(item));
                        string result = FXModbusProcessManagerInfo(deviceid);
#if DEBUG
                        CommServices.SendDebugData($"管理员关闭梯控:{result}");
#endif
                    }
                    else if (item.ControlType == 2 || item.ControlType == 3)
                    {
                        CommServices.SendDebugData("方星第三方协议，进入梯控或者开放权限:" + JsonConvert.SerializeObject(item));
                        string result = FXModbusProcessCancelManagerInfo(deviceid);
#if DEBUG
                        CommServices.SendDebugData($"管理员开启梯控:{result}");
#endif
                    }
                    else if (item.ControlType == 0)//点亮
                    {
                        CommServices.SendDebugData("方星第三方协议，点亮:" + JsonConvert.SerializeObject(item));
                        SignalPointDA signDa = new SignalPointDA();
                        List<SignalPoint> lst = signDa.GetFXSignalPointTypeListData(item.floor, deviceid, item.SignType);
                        if (lst == null || lst.Count <= 0) return $"第三方设备{deviceid}:没有点位表{item.floor}";
                        //if (lst.Count == 1)
                        //{
                        IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 2, lst[0].DeviceIP);
                        //}
                        //else
                        //{
                        //    IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
                        //}
                    }
                    else if (item.ControlType == 6)//授权
                    {
#if DEBUG
                        CommServices.SendDebugData("方星第三方协议，授权:" + JsonConvert.SerializeObject(item));
#endif
                        SignalPointDA signDa = new SignalPointDA();
                        List<SignalPoint> lst = signDa.GetFXSignalPointTypeListData(item.floor, deviceid, item.SignType);
                        if (lst == null || lst.Count <= 0) return $"第三方设备{deviceid}:没有点位表{item.floor}";

                        IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
                    }
                    else if (item.ControlType == 1)
                    {
                        CommServices.SendDebugData("方星第三方协议，外呼:" + JsonConvert.SerializeObject(item));
                        SignalPointDA signDa = new SignalPointDA();
                        List<SignalPoint> lst = signDa.GetFXSignalPointTypeListData(item.floor, deviceid, item.SignType);
                        if (lst == null || lst.Count <= 0) return $"第三方设备{deviceid}:没有点位表{item.floor}";
                        foreach (var sign in lst)
                        {
                            IGTCPServerMessageProcess.ProcessOutCall(sign, lst[0].DeviceIP);
                            Task.Delay(200).Wait();
                        }
                    }
                }
                catch
                {
                }
                Task.Delay(200).Wait();
            }


            return "";
        }

        public static string FXProcessManagerInfo()
        {
            List<IntPtr> lstPtrs = GlobalVariables.IGTCPServer.GetAllIntPtrs();
            foreach (var intptr in lstPtrs)
            {
                string ipaddress = GlobalVariables.IGTCPServer.GetIpAddress(intptr);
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
            }

            return "";
        }

        public static string FXModbusProcessManagerInfo(int SNO)
        {
            SignalPointDA signalPointDA = new SignalPointDA();
            SignalPoint signalPoint = signalPointDA.GetFXSignalPointData("梯控控制", SNO);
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
                return $"没有找到{SNO}绑定的CEMS";
            }

            return "";
        }

        public static string FXModbusProcessCancelManagerInfo(int SNO)
        {
            SignalPointDA signalPointDA = new SignalPointDA();
            SignalPoint signalPoint = signalPointDA.GetFXSignalPointData("梯控控制", SNO);
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.SNO == signalPoint.SNO && t.LiftMode == 1) return true;
                else return false;
            });
            if (item != null)
            {
                bool success = IGTCPServerMessageProcess.EnableLiftControl(signalPoint, item.DeviceIP);
            }
            else
            {
                return $"没有找到{SNO}绑定的CEMS";
            }

            return "";
        }

        public async static Task<string> XAModbusProcessSerialData(byte[] tdata)
        {
            try
            {
                //00-外呼+内呼-访客
                //02-外呼
                //04-内呼 业主互访
                //06 -开放所有楼栋
                //07 查询电梯运行状态
                List<SubDeviceInfo> subDeviceInfos = GlobalVariables.DeviceList;
                if (subDeviceInfos != null && subDeviceInfos.Count > 0)
                {
                    List<SubDeviceInfo> subDevice = subDeviceInfos.DistinctBy(x => x.SNO).ToList();
                    foreach (var item in subDevice)
                    {
                        int deviceid = item.SNO;
                        if (tdata[3] == 0x30 && tdata[4] == 0x30)//门禁开锁召梯，外呼门口机楼层，开放楼层权限
                        {
                            CommServices.SendDebugData("第三方485门禁开锁召梯：" + UTools.ToHexs(tdata));
                            return DSFProcessUnlockCallInfo(deviceid, tdata).Result;
                        }
                        else if (tdata[3] == 0x30 && tdata[4] == 0x32)//室内机召梯，外呼上行到室内机楼层
                        {
                            CommServices.SendDebugData("第三方485室内机召梯：" + UTools.ToHexs(tdata));
                            return DSFInSideProcessOutCallInfo(deviceid, tdata).Result;
                        }
                        else if (tdata[3] == 0x30 && tdata[4] == 0x34)//室内机开放本层权限，授权
                        {
                            CommServices.SendDebugData("第三方485室内机开放本层权限：" + UTools.ToHexs(tdata));
                            return DSFInSideProcessInCallInfo(deviceid, tdata).Result;
                        }
                        else if (tdata[3] == 0x30 && tdata[4] == 0x36)//开放本栋所有楼层，取消梯控
                        {
                            CommServices.SendDebugData("第三方485开放本栋所有楼层，进入梯控或者开放权限：" + UTools.ToHexs(tdata));
                            return DSFProcessManagerInfo(deviceid).Result;
                        }
                    }
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        public async static Task<string> DSFProcessManagerInfo(int SNO)
        {
            SignalPointDA signalPointDA = new SignalPointDA();
            SignalPoint signalPoint = signalPointDA.GetFXSignalPointData("梯控控制", SNO);
            var item = GlobalVariables.DeviceList.Find(t =>
            {
                if (t.SNO == signalPoint.SNO && t.LiftMode == 1) return true;
                else return false;
            });
            if (item != null)
            {
                bool success = IGTCPServerMessageProcess.EnableLiftControl(signalPoint, item.DeviceIP);
            }
            else
            {
                return $"没有找到{SNO}绑定的CEMS";
            }

            return "";
        }
        public async static Task<string> DSFProcessUnlockCallInfo(int SNO, byte[] data)
        {
            try
            {
                byte[] indoor_byte = new byte[2] { data[7], data[8] };
                int indoor_floor = int.Parse(UTools.ByteToAscii(indoor_byte));//门口机所在实际楼层
                if (indoor_floor > 1)
                {
                    indoor_floor = indoor_floor * -1 + 1;
                }
                DSFOutSideOutCallData(SNO, indoor_floor, 1);//门口机外呼前门上行
                string room = string.Empty;
                //房间数量
                byte[] room_total_byte = new byte[2] { data[9], data[10] };
                int room_total = int.Parse(UTools.ByteToAscii(room_total_byte));
                if (room_total > 1)
                {
                    for (int i = 0; i < room_total; i++)
                    {
                        byte[] floor_number = new byte[4] { data[11 + i * 4], data[12 + i * 4], data[13 + i * 4], data[14 + i * 4] };
                        room += UTools.ByteToAscii(floor_number) + ",";
                    }
                    room = room.Substring(0, room.Length - 1);
                }
                else
                {
                    byte[] floor_number = new byte[4] { data[11], data[12], data[13], data[14] };
                    room = UTools.ByteToAscii(floor_number);
                }
                DSFOutSideInCallData(SNO, room);//室外机内呼

                return "";
            }
            catch
            {
                return "";
            }
        }

        //室外机内呼
        public static bool DSFOutSideOutCallData(int SNO, int AFloor, int Type)
        {
            List<SignalPoint> point = signalPointDA.GetSignalPointListDataByAFloor(AFloor.ToString(), SNO, Type);
            CommServices.SendDebugData($"第三方:DSFOutSideOutCallData外呼调用数据signalPoint:{JsonConvert.SerializeObject(point)}");
            if (point != null)
            {
                foreach (var item in point)
                {
                    IGTCPServerMessageProcess.ProcessOutCall(item);
                    Thread.Sleep(200);
                }
            }
            return true;
        }

        //室外机内呼
        public static bool DSFOutSideInCallData(int SNO, string Rooms)
        {
            try
            {
                string[] array_room = Rooms.Split(',');//显示楼层
                if (array_room.Length > 1)
                {
                    //授权
                    for (int i = 0; i < array_room.Length; i++)
                    {
                        int Type = 0;//前门
                        string dfloor = array_room[i].Substring(0, 1) == "0" ? array_room[i].Substring(1, 1) : array_room[i].Substring(0, 2);
                        if (array_room[i].Substring(2, 2) == "02")
                        {
                            Type = 3;//后门
                        }
                        List<SignalPoint> lst = signalPointDA.GetSignalPointListDataByDFloor(dfloor, SNO, Type);
                        if (lst == null || lst.Count <= 0) return false;
                        CommServices.SendDebugData($"第三方:DSFOutSideInCallData授权调用数据signalPoint:{JsonConvert.SerializeObject(lst)}");
                        IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
                        Thread.Sleep(200);
                    }
                }
                else if (array_room.Length == 1)
                {
                    //点亮
                    int Type = 0;//前门
                    string dfloor = array_room[0].Substring(0, 1) == "0" ? array_room[0].Substring(1, 1) : array_room[0].Substring(0, 2);
                    if (array_room[0].Substring(2, 2) == "02")
                    {
                        Type = 3;//后门
                    }
                    List<SignalPoint> lst = signalPointDA.GetSignalPointListDataByDFloor(dfloor, SNO, Type);
                    if (lst == null || lst.Count <= 0) return false;
                    CommServices.SendDebugData($"第三方:DSFOutSideInCallData点亮调用数据signalPoint:{JsonConvert.SerializeObject(lst)}");
                    IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 2, lst[0].DeviceIP);
                    Thread.Sleep(200);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        //室内机外呼
        public async static Task<string> DSFInSideProcessOutCallInfo(int SNO, byte[] data)
        {
            try
            {
                string room = string.Empty;
                //室内机房间数量
                byte[] room_total_byte = new byte[2] { data[9], data[10] };
                int room_total = int.Parse(UTools.ByteToAscii(room_total_byte));
                if (room_total > 1)
                {
                    for (int i = 0; i < room_total; i++)
                    {
                        byte[] floor_number = new byte[4] { data[11 + i * 4], data[12 + i * 4], data[13 + i * 4], data[14 + i * 4] };
                        room += UTools.ByteToAscii(floor_number) + ",";
                    }
                    room = room.Substring(0, room.Length - 1);
                }
                else
                {
                    byte[] floor_number = new byte[4] { data[11], data[12], data[13], data[14] };
                    room = UTools.ByteToAscii(floor_number);
                }
                DSFInSideOutCallData(SNO, room);//室内机外呼

                return "";
            }
            catch
            {
                return "";
            }
        }

        public static bool DSFInSideOutCallData(int SNO, string Rooms)
        {
            try
            {
                string[] array_room = Rooms.Split(',');//显示楼层
                for (int i = 0; i < array_room.Length; i++)
                {
                    int Type = 2;//外呼下行前门
                    string dfloor = array_room[i].Substring(0, 1) == "0" ? array_room[i].Substring(1, 1) : array_room[i].Substring(0, 2);
                    if (array_room[i].Substring(2, 2) == "02")
                    {
                        Type = 5;//外呼下行后门
                    }
                    List<SignalPoint> lst = signalPointDA.GetSignalPointListDataByDFloor(dfloor, SNO, Type);
                    if (lst == null || lst.Count <= 0) return false;
                    foreach (var point in lst)
                    {
                        CommServices.SendDebugData("外呼数据：" + JsonConvert.SerializeObject(point));
                        IGTCPServerMessageProcess.ProcessOutCall(point);
                        Thread.Sleep(200);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        //室内机授权
        public async static Task<string> DSFInSideProcessInCallInfo(int SNO, byte[] data)
        {
            try
            {
                string room = string.Empty;
                //室内机房间数量
                byte[] room_total_byte = new byte[2] { data[9], data[10] };
                int room_total = int.Parse(UTools.ByteToAscii(room_total_byte));
                if (room_total > 1)
                {
                    for (int i = 0; i < room_total; i++)
                    {
                        byte[] floor_number = new byte[4] { data[11 + i * 4], data[12 + i * 4], data[13 + i * 4], data[14 + i * 4] };
                        room += UTools.ByteToAscii(floor_number) + ",";
                    }
                    room = room.Substring(0, room.Length - 1);
                }
                else
                {
                    byte[] floor_number = new byte[4] { data[11], data[12], data[13], data[14] };
                    room = UTools.ByteToAscii(floor_number);
                }
                DSFInSideInCallData(SNO, room);//室内机内呼

                return "";
            }
            catch
            {
                return "";
            }
        }

        public static bool DSFInSideInCallData(int SNO, string Rooms)
        {
            try
            {
                string[] array_room = Rooms.Split(',');//显示楼层
                for (int i = 0; i < array_room.Length; i++)
                {
                    int Type = 0;//前门
                    string dfloor = array_room[i].Substring(0, 1) == "0" ? array_room[i].Substring(1, 1) : array_room[i].Substring(0, 2);
                    if (array_room[i].Substring(2, 2) == "02")
                    {
                        Type = 3;//后门
                    }
                    List<SignalPoint> lst = signalPointDA.GetSignalPointListDataByDFloor(dfloor, SNO, Type);
                    if (lst == null || lst.Count <= 0) return false;
                    IGTCPServerMessageProcess.ProcessInCallMultiFloor(lst, 1, lst[0].DeviceIP);
                    Thread.Sleep(200);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
