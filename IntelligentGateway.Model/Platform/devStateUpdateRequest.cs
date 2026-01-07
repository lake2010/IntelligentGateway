using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class devStateUpdateRequest
    {
        public string deviceID { get; set; }
        public string deviceIP { get; set; }
        public string deviceName { get; set; }
        public int deviceState { get; set; }

    }
}
