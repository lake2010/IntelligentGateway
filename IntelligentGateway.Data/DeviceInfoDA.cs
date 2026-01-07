using Dapper;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Model.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Data
{
    public class DeviceInfoDA
    {
        public MasterDeviceInfo GetMasterDeviceInfo()
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    MasterDeviceInfo devInfo = conn.QueryFirst<MasterDeviceInfo>("SELECT * FROM masterdeviceinfo");
                    return devInfo;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public List<MasterDeviceInfo> GetAllMasterDeviceInfo()
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<MasterDeviceInfo> devInfo = conn.Query<MasterDeviceInfo>("SELECT * FROM masterdeviceinfo").AsList();
                    return devInfo;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }
        public List<SubDeviceInfo> GetSubDeviceInfo(int PID)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SubDeviceInfo> LstSubDeviceInfo = conn.Query<SubDeviceInfo>("SELECT * FROM subdeviceinfo where PID=@PID", new { PID = PID }).AsList();

                    return LstSubDeviceInfo;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public SubDeviceInfo GetSubDeviceInfo(string IPAddress)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {                   
                    SubDeviceInfo subDevice = conn.QueryFirst<SubDeviceInfo>("SELECT * FROM subdeviceinfo where DeviceIP=@IPAddress", new { IPAddress = IPAddress });
                    return subDevice;                          
                }
                catch (Exception e)
                {
                    return null;
                }            
            }
        }
        public bool UpdateDeviceState(string IPAddress,int StateID)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                //if (StateID == 1) StateID = 3; else StateID = 4;
                try
                {
                    int count = conn.Execute("Update subdeviceinfo set StateID = @StateID where DeviceIP=@IPAddress", new { IPAddress = IPAddress,StateID=StateID });
                    return true;
                
                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }
        public bool UpdateDeviceState1(ushort SNO, int StateID)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                //if (StateID == 1) StateID = 3; else StateID = 4;
                try
                {
                    int count = conn.Execute("Update subdeviceinfo set StateID = @StateID where SNO=@SNO", new { SNO = SNO, StateID = StateID });
                    return true;

                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }
        public bool UpdateSubDeviceInfo(SubDeviceInfo info)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {               
                try
                {
                    int count = conn.Execute("Update subdeviceinfo set LiftMode=@LiftMode,EventReportEnabled=@EventReportEnabled,StateIntervalTime=@StateIntervalTime where SNO=@SNO", info);
                    return count>0;

                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }       
        public string GetPanelIP(string DevNO)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    //string PanelIP = conn.ExecuteScalar<string>("SELECT Indent FROM paneldeviceinfo d inner join MasterDeviceInfo m on d.DID=m.ID where m.NO=@NO", new { NO = DevNO });
                    //if (string.IsNullOrEmpty(PanelIP))
                    //{
                       string PanelIP = conn.ExecuteScalar<string>("SELECT Indent FROM paneldeviceinfo d inner join subdeviceinfo s on d.DID=s.ID where s.SNO=@SNO", new { SNO = DevNO });
                   // }
                    if (string.IsNullOrEmpty(PanelIP))
                    {
                        return "";
                    }
                    else
                    {
                        return PanelIP;
                    }
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }

        public string GetPanelIP(string DevNO,string DevName)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    //string PanelIP = conn.ExecuteScalar<string>("SELECT Indent FROM paneldeviceinfo d inner join MasterDeviceInfo m on d.DID=m.ID where m.NO=@NO", new { NO = DevNO });
                    //if (string.IsNullOrEmpty(PanelIP))
                    //{
                    string PanelIP = conn.ExecuteScalar<string>("SELECT Indent FROM paneldeviceinfo d inner join subdeviceinfo s on d.DID=s.ID where s.SNO=@SNO and s.DeviceName=@DeviceName", new { SNO = DevNO, DeviceName=DevName });
                    // }
                    if (string.IsNullOrEmpty(PanelIP))
                    {
                        return "";
                    }
                    else
                    {
                        return PanelIP;
                    }
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }
        public List<SubDeviceInfo> GetAllSubDeviceInfo()
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SubDeviceInfo> LstSubDeviceInfo = conn.Query<SubDeviceInfo>("SELECT * FROM subdeviceinfo").AsList();

                    return LstSubDeviceInfo;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }
        public List<PanelDeviceInfo> GetAllPanelDeviceInfo()
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<PanelDeviceInfo> LstPanelDeviceInfo = conn.Query<PanelDeviceInfo>("SELECT * FROM PanelDeviceInfo").AsList();

                    return LstPanelDeviceInfo;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }
    }
}
