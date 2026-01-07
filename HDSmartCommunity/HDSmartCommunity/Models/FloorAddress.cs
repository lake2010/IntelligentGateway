using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity.Models
{
    public class FloorAddress
    {
        public int ID { get; set; }
        public string address { get; set; }
    }
    public class Address
    {
        public string name { get; set; }
        public string address { get; set; }
    }

    public class FloorInfo
    {
        public int ID { get; set; }
        public int physicsfloor { get; set; }
        public string displayfloor { get; set; }
        public int actualfloor { get; set; }
    }  
}
