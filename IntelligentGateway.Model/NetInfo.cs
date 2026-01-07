using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    public class NetInfo
    {
        public string Name { get; set; }
        public string IPAddress { get; set; }        
        public string GateWay { get; set; }
        public string MaskAddress {  get; set; }
        public string DNS { get; set; }
        public string PhysicalAddress { get; set; }
    }
}
