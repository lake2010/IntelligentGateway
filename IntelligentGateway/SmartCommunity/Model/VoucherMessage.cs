using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class VoucherMessage
    {
        public string Command { get; set; }
        public List<CardInfo> Data { get; set; }
    }

    public class CardInfo
    {
        public string credenceNo { get; set; }
        public string startTime { get; set; }
        public string opTime { get; set; }
        public string endTime { get; set; }
        public string subDeviceID { get; set; }
        public int CredenceType { get; set; }
        public string userID { get; set; }
        public int[] elevatorAuthFloor { get; set; }
        //public int UserType { get; set; }

    }
}
