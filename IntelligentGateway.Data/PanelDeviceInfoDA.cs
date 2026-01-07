using Dapper.Contrib.Extensions;
using Dapper;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Tools;
using Newtonsoft.Json;

namespace IntelligentGateway.Data
{
    public class PanelDeviceInfoDA
    {
        public bool UpdateAllDevState()
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    int _ = conn.Execute("Update paneldeviceinfo set StateID=@StateID;update subdeviceinfo set StateID=@StateID", new { StateID = 2 });
                    return _ > 0;
                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }
        public bool UpdateDevState(PanelDeviceInfo c)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    int _ = conn.Execute("Update paneldeviceinfo set StateID=@StateID,LastStatusTime=@LastStatusTime where PNO=@NO", new { StateID = c.StateID, LastStatusTime = c.LastStatusTime, NO = c.PNO });
                    return _ > 0;
                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }
        public bool InsertDeviceInfo(PanelDeviceInfo c)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    long _ = conn.Insert<PanelDeviceInfo>(c);
                    return _ > 0;
                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }
        public bool CheckDevExist(string NO)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    int _ = conn.ExecuteScalar<int>("select count(ID) from PanelDeviceInfo where PNO=@NO", new { NO = NO });
                    return _ > 0;
                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }
        public ushort GetDeviceIDFromPanel(string PanelIP)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    ushort DeviceID = conn.ExecuteScalar<ushort>("SELECT SNO FROM PanelDeviceInfo inner join subdeviceinfo on PanelDeviceInfo.did=subdeviceinfo.id where Indent=@PanelIP", new { PanelIP = PanelIP });
                    return DeviceID;
                }
                catch (Exception e)
                {
                    return 0;
                }
            }
        }
        public string GetSubDeviceIPFromPanel(string PNO)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    string? IPAddress = conn.ExecuteScalar<string>("SELECT DeviceIP FROM subdeviceinfo inner join PanelDeviceInfo on PanelDeviceInfo.did=subdeviceinfo.id where PNO=@PNO", new { PNO = PNO });
                    return IPAddress == null?"":IPAddress ;
                }
                catch (Exception e)
                {
                    return "";
                }
            }
        }
    }
}
