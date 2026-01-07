using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity.Models
{
    public class ResponseMessage
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
        public object data { get; set; }
        public int total { get; set; }
    }
}
