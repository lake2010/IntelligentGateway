using HPSocket;
using HPSocket.Ssl;
using HPSocket.WebSocket;
using IntelligentGateway.Tools;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class DebugSerialWebSocketServer
    {
        WebSocketServer _websocketServer = null;
        public DebugSerialWebSocketServer(string host, int port)
        {
            _websocketServer = new WebSocketServer($"{host}:{port}");
            if (host.Contains("wss"))
            {
                _websocketServer.SslConfiguration = new SslConfiguration
                {
                    FromMemory = false,
                    VerifyMode = SslVerifyMode.None,
                };
            }
            _websocketServer.PingInterval = 30000;
            _websocketServer.IgnoreCompressionExtensions = true;
            _websocketServer.AddHub<DebugHub>("/");
        }
        public void Close(IntPtr intptr)
        {
            _websocketServer.Close(intptr);
        }
        public bool Start()
        {
            bool success = true;
            if (!_websocketServer.HasStarted)
            {
                success = _websocketServer.Start();
            }
            else
            {
#if DEBUG
                Console.WriteLine("DebugWebSocketServer:已经启动!");
#endif
            }
#if DEBUG
            Console.WriteLine("DebugWebSocketServer:" + success);
#endif
            return success;
        }
        public bool IsStarted
        {
            get { return this._websocketServer.HasStarted; }
        }
        public List<IntPtr> GetAllClientIntPtrs
        {
            get
            {
                return this._websocketServer.GetAllConnectionIds();
            }
        }
        public DebugHub CompassHub
        {
            get
            {
                return _websocketServer.GetHub<DebugHub>("/");
            }
        }
        public bool SendData(IntPtr ConnID, byte[] Data, int Length)
        {
            bool success = _websocketServer.Send(ConnID, HPSocket.WebSocket.OpCode.Text, Data, Length);
            return success;
        }
        public bool Stop() { return _websocketServer.Stop(); }

    }
}
