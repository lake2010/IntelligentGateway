using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class eventRecordRequest
    {
        public string deviceID {  get; set; }
        public string recordTime {  get; set; }
        public string personID {  get; set; }
        public int verifyMode { get; set; }
        public string verifyDeviceID { get; set; }
        public string capturePic { get; set; }
    }
}
