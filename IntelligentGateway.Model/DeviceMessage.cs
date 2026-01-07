using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    public class DeviceMessage
    {
        public string DeviceIP { get;set; }
        public ushort SNO { get; set; }        
        public int SignClassID { get; set; }       
        public byte[] ByteNO { get; set; }
        public byte EventReportEnabled { get; set; }
        public int StateIntervalTime { get; set; }//电梯上报时间
    }

    public class MachineTypeInfo
    {
        public string Type { get; set; }
        public string MachineName { get; set; }
    }
}
