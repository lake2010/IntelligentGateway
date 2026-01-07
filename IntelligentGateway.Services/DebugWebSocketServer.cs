using HPSocket.Ssl;
using HPSocket.WebSocket;
using HPSocket;
using IntelligentGateway.Tools;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class DebugWebSocketServer
    {
        WebSocketServer _websocketServer = null;
        public DebugWebSocketServer(string host, int port)
        {
            _websocketServer = new WebSocketServer($"{host}:{port}");
            if (host.Contains("wss"))
            {
                _websocketServer.SslConfiguration = new SslConfiguration
                {
                    FromMemory = false,
                    VerifyMode = SslVerifyMode.None,
                    //CaPemCertFileOrPath = "H:\\BaiduNetdiskDownload\\ssltest\\root.crt",
                    //PemCertFile = "H:\\BaiduNetdiskDownload\\ssltest\\server.crt",
                    //PemKeyFile = "H:\\BaiduNetdiskDownload\\ssltest\\server.key",
                    //KeyPassword = "123456"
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
    public class DebugHub : IHub
    {
        private ConcurrentDictionary<int, IntPtr> _connIDs = new ConcurrentDictionary<int, IntPtr>();
        ConcurrentDictionary<int, IntPtr> _wechatConnIDs = new ConcurrentDictionary<int, IntPtr>();
        public event MessageProcess MessageProcessEvent;
        public event WebsocketClose WebsocketClose;

        public HandleResult OnClose(IWebSocketServer sender, IntPtr connId, SocketOperation socketOperation, int errorCode)
        {
#if DEBUG
            Console.WriteLine($"DebugWebSocketServer-OnClose:{connId},socketoperation:{socketOperation},errorCode:{errorCode}");
            Log.Debug($"DebugWebSocketServer-OnClose:{connId},socketoperation:{socketOperation},errorCode:{errorCode}");
#endif         
            if (WebsocketClose != null)
            {
                WebsocketClose(connId);
            }
            return HandleResult.Ok;
        }

        public HandleResult OnMessage(IWebSocketServer sender, IntPtr connId, bool final, HPSocket.WebSocket.OpCode opCode, byte[] mask, byte[] data)
        {
#if DEBUG
            Console.WriteLine($"OnMessage:{connId},OpCode:{opCode},mask:{string.Join(',', mask)},data:{System.Text.Encoding.UTF8.GetString(data)}");
            //Log.Debug($"OnMessage:{connId},OpCode:{opCode},mask:{string.Join(',', mask)},data:{System.Text.Encoding.UTF8.GetString(data)}");
#endif  
            if (MessageProcessEvent != null) MessageProcessEvent(connId, data);
            return HandleResult.Ok;
        }
        public HandleResult OnOpen(IWebSocketServer sender, IntPtr connId)
        {
#if DEBUG
            Console.WriteLine($"DebugWebSocketServerOnOpen:{connId}");
            Log.Debug($"DebugWebSocketServerOnOpen:{connId}");
#endif
            return HandleResult.Ok;
        }
        public void OnPing(IWebSocketServer sender, IntPtr connId, byte[] data)
        {
#if DEBUG
            Console.WriteLine($"DebugWebSocketServerOnPing:{connId},data:{System.Text.Encoding.UTF8.GetString(data)}");
            Log.Debug($"DebugWebSocketServerOnPing:{connId},data:{System.Text.Encoding.UTF8.GetString(data)}");
#endif
        }

        public void OnPong(IWebSocketServer sender, IntPtr connId, byte[] data)
        {
#if DEBUG
            Console.WriteLine($"DebugWebSocketServerOnPong:{connId},data:{System.Text.Encoding.UTF8.GetString(data)}");
           // Log.Debug($"DebugWebSocketServerOnPong:{connId},data:{System.Text.Encoding.UTF8.GetString(data)}");
#endif

        }
    }
}
