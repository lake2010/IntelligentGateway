using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class SignalPointServices
    {
        public ResponseMessage InsertList(List<SignalPoint> List)
        {
            ResponseMessage response = new ResponseMessage();
            int ClassID = 0;    
            if (List.Count > 0)
            {
                ClassID = List[0].ClassID;
            }
            else
            {
                response.errcode = 1;
                response.adddata = "没有数据!";
                return response;
            }
            
            CommDA<SignalPoint> commDA = new CommDA<SignalPoint>();

            foreach (SignalPoint signalPoint in List)
            {
                if (signalPoint.Name.Contains("外呼上行登记后门"))
                {
                    signalPoint.TypeID = 4;
                    string strFloorID = signalPoint.Name.Replace("外呼上行登记后门", "");
                    if (string.IsNullOrEmpty(strFloorID))
                    {
                        response.errcode = 1;
                        response.errmsg = $"{signalPoint.Name}不包含楼层信息!";
                        return response;
                    }
                    signalPoint.FloorID = int.Parse(strFloorID);
                }
                else if (signalPoint.Name.Contains("外呼上行登记"))
                {
                    signalPoint.TypeID = 1;
                    string strFloorID = signalPoint.Name.Replace("外呼上行登记", "");
                    if (string.IsNullOrEmpty(strFloorID))
                    {
                        response.errcode = 1;
                        response.errmsg = $"{signalPoint.Name}不包含楼层信息!";
                        return response;
                    }
                    signalPoint.FloorID = int.Parse(strFloorID);
                }
                else if (signalPoint.Name.Contains("外呼下行登记后门"))
                {
                    signalPoint.TypeID = 5;
                    string strFloorID = signalPoint.Name.Replace("外呼下行登记后门", "");
                    if (string.IsNullOrEmpty(strFloorID))
                    {
                        response.errcode = 1;
                        response.errmsg = $"{signalPoint.Name}不包含楼层信息!";
                        return response;
                    }
                    signalPoint.FloorID = int.Parse(strFloorID);
                }
                else if (signalPoint.Name.Contains("外呼下行登记"))
                {
                    signalPoint.TypeID = 2;
                    string strFloorID = signalPoint.Name.Replace("外呼下行登记", "");
                    if (string.IsNullOrEmpty(strFloorID))
                    {
                        response.errcode = 1;
                        response.errmsg = $"{signalPoint.Name}不包含楼层信息!";
                        return response;
                    }
                    signalPoint.FloorID = int.Parse(strFloorID);
                }
                else if (signalPoint.Name.Contains("内呼登记后门"))
                {
                    string strFloorID = signalPoint.Name.Replace("内呼登记后门", "");
                    if (string.IsNullOrEmpty(strFloorID))
                    {
                        response.errcode = 1;
                        response.errmsg = $"{signalPoint.Name}不包含楼层信息!";
                        return response;
                    }
                    signalPoint.TypeID = 3;
                    signalPoint.FloorID = int.Parse(strFloorID);
                }
                else if (signalPoint.Name.Contains("内呼登记"))
                {
                    string strFloorID = signalPoint.Name.Replace("内呼登记", "");
                    if (string.IsNullOrEmpty(strFloorID))
                    {
                        response.errcode = 1;
                        response.errmsg = $"{signalPoint.Name}不包含楼层信息!";
                        return response;
                    }
                    signalPoint.TypeID = 0;
                    signalPoint.FloorID = int.Parse(strFloorID);
                }
                else
                {
                    signalPoint.TypeID = 0;
                }
            }
            string sqlInsert = "INSERT INTO signalpoint(ClassID,Name,RSL,FloorID,RecordValue,AuthorizeValue,TypeID, DFloorID,AFloorID) VALUES (@ClassID,@Name,@RSL,@FloorID,@RecordValue, @AuthorizeValue,@TypeID, @DFloorID,@AFloorID)";

            string result = commDA.InsertList(sqlInsert, List,ClassID);
            if (!result.Contains("success"))
            {
                response.errcode = 1;
                response.errmsg = result;
            }
            CommServices.SignalPointList();
            return response;
        }

        public bool DeleteList(List<SignalPoint> List)
        {
            CommDA<SignalPoint> commDA = new CommDA<SignalPoint>();
            foreach (SignalPoint signalPoint in List)
            {
                string result = commDA.Delete(signalPoint);
                if (!result.Contains("success"))
                {
                    return false;
                }
            }

            return true;
        }

        public static void startCheckSignalPoint()
        {
            if(string.IsNullOrEmpty(GlobalVariables.SignalPointSetting.ClearTime))
            {
#if DEBUG
                CommServices.SendDebugData($"没有设置清除授权点位ClearTime!");
                Log.Debug($"没有设置清除授权点位ClearTime!");
                GlobalVariables.SignalPointSetting.ClearTime = "120";
#endif
            }
            if (string.IsNullOrEmpty(GlobalVariables.SignalPointSetting.ControlClearTime))
            {
#if DEBUG
                CommServices.SendDebugData($"没有设置清除梯控点位ClearTime!");
                Log.Debug($"没有设置清除梯控点位ClearTime!");
                GlobalVariables.SignalPointSetting.ControlClearTime = "30";
#endif
            }
            double clearTime = double.Parse(GlobalVariables.SignalPointSetting.ClearTime);
            double controlClearTime = double.Parse(GlobalVariables.SignalPointSetting.ControlClearTime);
            Task t = Task.Factory.StartNew(() =>
            {
                List<string> lstRemove = new List<string>();
                NetDev ndev = new NetDev();
                while (true)
                {
                    //foreach (var item in GlobalVariables.SignalPointClearList)
                    //{
                    //    if (DateTime.Now.Subtract(item.ClearTime).TotalSeconds > clearTime)
                    //    {
                    //        try
                    //        {
                    //            bool success = IGTCPServerMessageProcess.ProcessPointClear(item);
                    //            if (success)
                    //            {
                    //                GlobalVariables.SignalPointClearList.Remove(item);
                    //            }
                    //        }
                    //        catch
                    //        {

                    //        }
                    //    }
                    //}
                    lock (GlobalVariables.SignalPointClearLock)
                    {
                        GlobalVariables.SignalPointClearList.RemoveAll(item => { 
                            if (DateTime.Now.Subtract(item.ClearTime).TotalSeconds > clearTime)
                            {
                                 bool success = IGTCPServerMessageProcess.ProcessPointClear(item);
                                Task.Delay(1000).Wait();
                                //if (success) return true; 无论成功与否都删除，因为可能数据库登记设备的ip是错误的。导致删除不了
                                // else return false;
                                return true;
                            }
                             else return false; 
                        });
                    }
                    lock (GlobalVariables.EnableControlLock)
                    {
                        GlobalVariables.ControlClears.RemoveAll(item =>
                        {
                            if (DateTime.Now.Subtract(item.ClearTime).TotalSeconds > controlClearTime)
                            {
                                if (item.ClearType == 0)
                                {
                                    bool success = IGTCPServerMessageProcess.EnableLiftControl(item.signalPoint, item.subDevice);
#if DEBUG
                                CommServices.SendDebugData($"清除信号:恢复梯控开启!{JsonConvert.SerializeObject(item.signalPoint) }:{JsonConvert.SerializeObject(item.subDevice)}:{success}");
#endif
                                    //if (success) return true; 无论成功与否都删除，因为可能数据库登记设备的ip是错误的。导致删除不了
                                    //else return false;
                                    return true;
                                }
                                else
                                {
                                    bool success = IGTCPServerMessageProcess.DisableLiftControl(item.signalPoint, item.subDevice);
#if DEBUG
                                    CommServices.SendDebugData($"清除信号:恢复梯控关闭!{JsonConvert.SerializeObject(item.signalPoint)}:{JsonConvert.SerializeObject(item.subDevice)}:{success}");
#endif
                                    //if (success) return true;
                                    //else return false;
                                    return true;
                                }
                            }
                            else return false;
                        });
                    }
                    Task.Delay(5000).Wait();
                }
            });
        }
    }
}
