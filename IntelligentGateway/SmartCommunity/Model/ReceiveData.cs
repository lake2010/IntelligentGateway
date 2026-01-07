using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class ReceiveData
    {
        public string Command { get; set; }
        public string DeviceID { get; set; }
        public string Signature { get; set; }
        public int Seq { get; set; }
        public string TimeStamp { get; set; }
        public int Result { get; set; }
        public List<object> Data { get; set; }
    }

    public class InitReplayData
    {
        public string Command { get; set; }
        public int Result { get; set; }
    }

    public class SendData
    {
        public string Command { get; set; }
        public object Data { get; set; }
    }
}
