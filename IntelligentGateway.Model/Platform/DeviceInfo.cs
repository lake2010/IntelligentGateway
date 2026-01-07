using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class DeviceInfo
    {
        public int stateIntervalTime { get; set; }
        public string deviceID { get; set; }
        public string deviceIP { get; set; }
        public string devDateTime { get; set; }
        public int deviceState { get; set; }
        public int errNO { get; set; }
        public int liftMode { get; set; }
        public int eventReportEnabled { get; set; }
        public int devRestart { get; set; }
    }
}
