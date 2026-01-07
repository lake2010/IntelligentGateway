using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class ParamType
    {
        public int ID { get; set; }
        public string typename { get; set; }
    }

    public class DevParam
    {
        public string version { get; set; }

        public int mode { get; set; }
    }
}
