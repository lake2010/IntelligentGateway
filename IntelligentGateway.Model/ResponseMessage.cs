using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    public class ResponseMessage
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
        public object data { get; set; }
        public object adddata { get; set; }
        public int totalrecords { get; set; }
    }
}
