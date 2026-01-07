using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Panel
{
    public class NetDev
    {
        public string DevNo { get; set; }
        public DateTime OnLineTime { get; set; }
        //public byte NetStatus { get; set; }
        public byte Status { get; set; }
        public bool IsUpdateData { get; set; }  
        public AutoResetEvent autoResetEvent { get; set; }
        public object AttachData { get; set; }
    }
}
