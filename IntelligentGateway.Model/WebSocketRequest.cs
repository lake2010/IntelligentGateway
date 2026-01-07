using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    public class WebSocketRequest
    {
        public string method { get; set; }
        public object data { get; set; }
        public int req_id { get; set; }      

    }
}
