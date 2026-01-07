using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class ParameterReadMessage
    {
        public string Command { get; set; }
        public ParameterRead Data { get; set; }
    }
    public class ParameterRead
    {
        public string deviceID { get; set; }
        public string fileServerUrl { get; set; }
        public string ntpServer { get; set; }
        public string httpUserName { get; set; }
        public string httpPassword { get; set; }
        public string liftCarNumber { get; set; }
        public string workMode { get; set; }
        public string lightMode { get; set; }
        public string intervalTime { get; set; }
    }

    public class ParameterSetMessage
    {
        public string Command { get; set; }
        public ParameterSet Data { get; set; }
    }
    public class ParameterSet
    {
        public string fileServerUrl { get; set; }
        public string ntpServer { get; set; }
        public string httpUserName { get; set; }
        public string httpPassword { get; set; }
        public string liftCarNumber { get; set; }
        public string workMode { get; set; }
        public string lightMode { get; set; }
        public string intervalTime { get; set; }
    }
}
