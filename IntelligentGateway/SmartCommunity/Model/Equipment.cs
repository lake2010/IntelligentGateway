using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class Equipment
    {
        public int ID { get; set; }
        public string devtype { get; set; }
        public int state { get; set; }
        public string actiontime { get; set; }
        public string reason { get; set; }
        public int Recordhead { get; set; }//记录头
        public int Recordtail { get; set; }//记录尾
        public string t1 { get; set; }
    }

    public class ElevatorEquipment
    {
        public string Command { get; set; }
        public List<Device> Data { get; set; }
    }
    public class Device
    {
        public string deviceID { get; set; }
        public int State { get; set; }
        public int Floor { get; set; }
        public int Dicrection { get; set; }
    }
}
