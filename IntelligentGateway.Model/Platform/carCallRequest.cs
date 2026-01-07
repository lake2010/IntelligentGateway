using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    public class carCallRequest:robotBase
    {
        public int carDoor { get; set; }
        public int desDoor { get; set; }
    }
}
