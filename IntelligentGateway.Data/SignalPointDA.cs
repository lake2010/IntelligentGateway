using Dapper;
using IntelligentGateway.Model;
using IntelligentGateway.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IntelligentGateway.Data
{
    public class SignalPointDA
    {
        public SignalPoint GetSignalPointData(int FloorID, int TypeID, int DFloor)//0物理楼层1.门口机显示楼层2.cems显示楼层
        {
            string strSql = string.Empty;
            if (DFloor == 2)
            {
                strSql = "SELECT * FROM signalpoint Where DFloorID=@FloorID and TypeID=@TypeID";
            }
            else if (DFloor == 1)
                strSql = "SELECT * FROM signalpoint Where AFloorID=@FloorID and TypeID=@TypeID";
            else
                strSql = "SELECT * FROM signalpoint Where FloorID=@FloorID and TypeID=@TypeID";
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>(strSql, new { FloorID = FloorID, TypeID = TypeID });
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(int FloorID,int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }
        public SignalPoint GetSignalPointData(string Name)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>("SELECT * FROM signalpoint Where Name=@Name", new { Name = Name });
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(string Name):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public SignalPoint GetSignalPointData(string Name, int SNO)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>("SELECT * FROM signalpoint Where Name=@Name AND ClassID=(SELECT SignClassID FROM Subdeviceinfo WHERE `SNO`=@SNO)", new { Name = Name, SNO = SNO });
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(string Name):" + e.ToString());
#endif
                    return null;
                }
            }
        }
        public SignalPoint GetSignalPointData(string Name, string DeviceID)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>("select sp.ID,sp.AFloorID,sp.AuthorizeValue,sp.ClassID,sp.DFloorID,sp.FloorID,sp.`Name`,sp.RSL,sp.RecordValue,sp.TypeID,sinfo.SNO from signalpoint sp inner join subdeviceinfo sinfo on sp.ClassID = sinfo.SignClassID inner join paneldeviceinfo pinfo on pinfo.DID = sinfo.ID where sp.`Name` = @Name and pinfo.PNO=@DeviceID", new { Name = Name, DeviceID = DeviceID });
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(string Name):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public SignalPoint GetFXSignalPointData(string Name, int SNO)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>("select DISTINCT(sinfo.DeviceIP),sp.ID,sp.AFloorID,sp.AuthorizeValue,sp.ClassID,sp.DFloorID,sp.FloorID,sp.`Name`,sp.RSL,sp.RecordValue,sp.TypeID,sinfo.SNO from signalpoint sp inner join subdeviceinfo sinfo on sp.ClassID = sinfo.SignClassID inner join paneldeviceinfo pinfo on pinfo.DID = sinfo.ID where sp.`Name` = @Name and sinfo.SNO=@SNO", new { Name = Name, SNO = SNO });
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(string Name):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public SignalPoint GetSignalPointDataFromClass(string Name, int ClassID)
        {
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>("SELECT * FROM signalpoint Where Name=@Name AND ClassID=@ClassID", new { Name = Name, ClassID = ClassID });
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(string Name,int ClassID):" + e.ToString());
#endif
                    return null;
                }
            }
        }
        public SignalPoint GetSignalPointPFloorData(int TypeID, string DFloorID, string DeviceNO)
        {
            string strSql = string.Format("SELECT * FROM signalpoint Where DFloorID='{0}' and TypeID={1} and NO=((SELECT SignType FROM masterdeviceinfo WHERE `NO`={2}))", DFloorID, TypeID, DeviceNO);
            Log.Debug("查询:" + strSql);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    SignalPoint point = conn.QueryFirst<SignalPoint>(strSql);
                    return point;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(int FloorID,int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }
        public List<SignalPoint> GetSignalPointListData(string Filter, string DeviceNO)
        {
            string strSql = string.Format("SELECT s.Name,RSL,FloorID,RecordValue,AuthorizeValue,DeviceIP FROM SignalPoint s inner join subdeviceinfo info on s.ClassID = info.SignClassID inner join paneldeviceinfo pinfo on pinfo.DID = info.id where s.FloorID in({0}) and s.TypeID=0 and PNO='{1}'", Filter, DeviceNO);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointListData(string Filter, string DeviceNO):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetSignalPointListData(string Filter, int SNO)
        {
            string strSql = string.Format("SELECT s.Name,RSL,FloorID,RecordValue,AuthorizeValue,DeviceIP FROM SignalPoint s inner join subdeviceinfo info on s.ClassID = info.SignClassID where s.FloorID in({0}) and s.TypeID=0 and info.SNO={1}", Filter, SNO);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointListData(string Filter, int SNO):" + e.ToString());
#endif
                    return null;
                }
            }
        }


        public List<SignalPoint> GetSignalPointTypeListData(string Filter, int SNO, int TypeID)
        {
            string strSql = string.Format("SELECT DISTINCT( DeviceIP),s.Name,RSL,FloorID,RecordValue,AuthorizeValue FROM SignalPoint s inner join subdeviceinfo info on s.ClassID = info.SignClassID where s.FloorID in({0}) and s.TypeID={2} and info.SNO={1}", Filter, SNO, TypeID);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointTypeListData(string Filter, int SNO, int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetFXSignalPointTypeListData(string Filter, int SNO, int TypeID)
        {
            string strSql = string.Format("SELECT DISTINCT(DeviceIP),s.Name,RSL,FloorID,RecordValue,AuthorizeValue FROM SignalPoint s inner join subdeviceinfo info on s.ClassID = info.SignClassID where s.FloorID in({0}) and s.TypeID={2} and info.SNO={1}", Filter, SNO, TypeID);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetFXSignalPointTypeListData(string Filter, int SNO, int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }
        public List<SignalPoint> GetSignalPFloorPointListData(int TypeID, string PFloorID, string DeviceNO)
        {
            string strSql = string.Format("SELECT * FROM signalpoint Where FloorID in({0}) and TypeID={1} and ClassID in ((SELECT SignClassID FROM subdeviceinfo WHERE `SNO`={2}))", PFloorID, TypeID, DeviceNO);
            Log.Debug("查询:" + strSql);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(int FloorID,int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetSignalDFloorPointListData(int TypeID, string DFloorID, string DeviceNO)
        {
            string strSql = string.Format("SELECT * FROM signalpoint Where DFloorID ='{0}' and TypeID={1} and NO=((SELECT SignType FROM masterdeviceinfo WHERE `NO`={2}))", DFloorID, TypeID, DeviceNO);
            Log.Debug("查询:" + strSql);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalDFloorPointListData(int FloorID,int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetAllPointListData(string name)
        {
            string strSql = string.Format("SELECT * FROM signalpoint Where Name like '%{0}%'", name);

            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(int FloorID,int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetAllPointType()
        {
            string strSql = string.Format("SELECT DISTINCT(no) FROM signalpoint");

            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointData(int FloorID,int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetSignalPointListDataByDFloor(string Filter, int SNO, int TypeID)
        {
            string strSql = string.Format("SELECT DISTINCT(DeviceIP),s.Name,RSL,FloorID,RecordValue,AuthorizeValue FROM SignalPoint s inner join subdeviceinfo info on s.ClassID = info.SignClassID where s.DFloorID='{0}' and s.TypeID={2} and info.SNO={1}", Filter, SNO, TypeID);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointListDataByDFloor(string Filter, int SNO, int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }

        public List<SignalPoint> GetSignalPointListDataByAFloor(string Filter, int SNO, int TypeID)
        {
            string strSql = string.Format("SELECT DISTINCT(DeviceIP),s.Name,RSL,FloorID,RecordValue,AuthorizeValue FROM SignalPoint s inner join subdeviceinfo info on s.ClassID = info.SignClassID where s.AFloorID='{0}' and s.TypeID={2} and info.SNO={1}", Filter, SNO, TypeID);
            using (var conn = DataFactory.GetMYSQLConnection())
            {
                try
                {
                    List<SignalPoint> infos = conn.Query<SignalPoint>(strSql).AsList();
                    return infos;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("GetSignalPointListDataByDFloor(string Filter, int SNO, int TypeID):" + e.ToString());
#endif
                    return null;
                }
            }
        }
    }
}
