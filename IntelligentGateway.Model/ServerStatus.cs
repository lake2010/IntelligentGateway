using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    public class ServerStatus
    {
        public bool TPWebsocketIsRun { get; set; }
        public bool WebSocketClientIsConnected { get; set; }
        public bool SerialPortServerIsOpen { get; set; }
        public bool IGTCPServerIsRun { get; set; }
    }
}
