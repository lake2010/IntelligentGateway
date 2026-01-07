using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class ModeRecord
    {
        public int ID { get; set; }
        public int workmode { get; set; }
        public string updatetime { get; set; }
        public string reason { get; set; }
        public int Recordhead { get; set; }//记录头
        public int Recordtail { get; set; }//记录尾
        public string t1 { get; set; }
    }
}
