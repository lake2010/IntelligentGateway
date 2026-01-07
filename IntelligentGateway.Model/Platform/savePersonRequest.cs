using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class savePersonRequest 
    {
        public List<deviceInfoRequest> deviceInfos { get; set; }
        public List<PersonInfo> personInfos { get; set; }
    }
    public class delPersonRequest 
    {
        public List<deviceInfoRequest> deviceInfos { get; set; }
        public List<personInfoRequest> personInfos { get; set; }
    }
    public class deviceInfoRequest
    {
        public string deviceID { get; set; }
        public string deviceName { get; set; }
    }
    public class personInfoRequest
    {
        public string personID { get; set; }
    }
}
