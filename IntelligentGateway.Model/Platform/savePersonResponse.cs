using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class savePersonResponse  //add,update,del回复
    {
        public string deviceID { get;set; }
        public string personID { get;set; }
        public string deviceName { get; set; }
        public int errNO { get;set; }
    }
    public class setParameterResponse
    {
        public string deviceID { get; set; }
        public int errNO { get; set; }
    }
    
}
