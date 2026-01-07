using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class liftStatusRequest
    {
        public string deviceID { get; set; }
        public string smaplingTime { get; set; }
        public int pFloor { get; set; }
        public int direction { get; set; }
        public int door { get; set; }
        public int fault { get; set; }
        public int oss { get; set; }
        public int control { get; set; }
        public string dFloor { get; set; }
       // public int type { get; set; }
    }
}
