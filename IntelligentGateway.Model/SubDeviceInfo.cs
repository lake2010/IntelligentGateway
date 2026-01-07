using Dapper.Contrib.Extensions;
using IntelligentGateway.Model.Attribute;
using IntelligentGateway.Model.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{   
    
    [Serializable]
    [Table("SubDeviceInfo")]
    public class SubDeviceInfo : IBase
    {
        [Key]
        public int ID { get; set; }
        public int PID { get; set; }
        public ushort SNO { get; set; }       
        public string DeviceName { get; set; }
        public string DeviceIP { get; set; }  
        [ForeignRel("ClassInfo", "ID", "SignClassID")]
        public int SignClassID { get; set; }
        [Write(false)]
        [FSelect("ClassInfo")]
        public string ClassName {  get; set; }  
        public byte? LiftMode { get; set; }
        public byte? EventReportEnabled { get; set; }
        public int? StateIntervalTime { get; set; }//电梯上报时间
        public int StateID { get; set; }
        [Write(false)]
        [Ignore]
        public int DevRestart { get; set; }
        [Write(false)]
        [Ignore]
        public byte[] ByteNO { get; set; }
        [Write(false)]
        [Ignore]
        public int? TotalRecords { get; set; }
        [Write(false)]
        [Ignore]
        public string DeviceID { get; set; }
        [Write(false)]
        [Ignore]
        public int OpenCount { get; set; }
        [Write(false)]
        [Ignore]
        public int CloseCount { get; set; }

    }   
}
