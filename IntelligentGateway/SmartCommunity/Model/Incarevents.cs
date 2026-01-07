using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class Incarevents
    {
        public int ID { get; set; }
        public string UUID { get; set; }
        public int credenctype { get; set; }
        public string serialnumber { get; set; }
        public int operatetype { get; set; }
        public string cmdtime { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public string ttrAMA2_data { get; set; }
        public string ttrAMA3_data { get; set; }
        public int Recordhead { get; set; }//记录头
        public int Recordtail { get; set; }//记录尾
        public string t1 { get; set; }
        public string typename { get; set; }
        public string operatename { get; set; }
    }
}
