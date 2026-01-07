using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class Outcarevents
    {
        public int ID { get; set; }
        public string serialnumber { get; set; }
        public string cmd { get; set; }
        public string cmdtime { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public string ttrAMA1_data { get; set; }
        public string ttrAMA3_data { get; set; }
        public string t1 { get; set; }
        public int Recordhead { get; set; }//记录头
        public int Recordtail { get; set; }//记录尾
    }
}
