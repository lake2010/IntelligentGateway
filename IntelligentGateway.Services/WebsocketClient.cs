using HPSocket.WebSocket;
using System.Net.Sockets;
using System.Reflection.Emit;
using HPSocket;
using IntelligentGateway.Model;
using Newtonsoft.Json;
using IntelligentGateway.Tools;
namespace IntelligentGateway.Services
{
    public delegate void OnWSTextHandler(HPSocket.IWebSocketAgent sender, IntPtr connId, byte[] data);
    public class WebSocketClient
    {
        WebSocketAgent _webSocketAgent;
        string _projectKey = string.Empty;
        volatile bool _isClose = false;
        byte[] pongData = null;
        public event OnWSTextHandler OnWSText;
        private IntPtr _connId;
        private bool _isRun;
        public IntPtr ConnID
        {
            get { return _connId; }
        }
        public bool IsConnected
        {
            get { return _isRun; }
        }       
        public WebSocketClient(string Host)
        {
            _webSocketAgent = new WebSocketAgent(Host);    
            _webSocketAgent.IgnoreCompressionExtensions = true;
            _webSocketAgent.OnOpen += _webSocketAgent_OnOpen;
            _webSocketAgent.OnClose += _webSocketAgent_OnClose;
            _webSocketAgent.OnMessage += _webSocketAgent_OnMessage;
            _webSocketAgent.OnPing += _webSocketAgent_OnPing;          
            
        }     
        private HPSocket.HandleResult _webSocketAgent_OnMessage(HPSocket.IWebSocketAgent sender, IntPtr connId, bool final, HPSocket.WebSocket.OpCode opCode, byte[] mask, byte[] data)
        {
#if DEBUG
            Console.WriteLine($"OnMessage:{connId},OpCode:{opCode},mask:{string.Join(',', mask)},data:{System.Text.Encoding.UTF8.GetString(data)}");
            CommServices.SendDebugData($"OnMessage:{connId},OpCode:{opCode},mask:{string.Join(',', mask)},data:{System.Text.Encoding.UTF8.GetString(data)}");            
#endif
            if (opCode == HPSocket.WebSocket.OpCode.Text)
            {
                if (OnWSText != null)
                {
                    OnWSText(sender, connId, data);
                }                         
            }
            return HandleResult.Ok;
        }
        public bool Start()
        {
            bool success = true;
            if (!_webSocketAgent.HasStarted)
            {
                success = _webSocketAgent.Start();
            }
            if (success)
            {
                try
                {
                    _webSocketAgent.Connect();
                    _isRun = true;
                }
                catch (Exception e)
                {
#if DEBUG
                    Log.Debug("firststart websocket Connect:" + e.ToString());
#endif
                    StartReconnect();
                    success = false;
                    
                } 
               
            }
            else
            {
                success = false;
            }

#if DEBUG
            Console.WriteLine("websocket:" + success);
            Log.Debug("websocket:" + success);
#endif
            return success;
        }


        private void _webSocketAgent_OnPing(HPSocket.IWebSocketAgent sender, IntPtr connId, byte[] data)
        {
#if DEBUG
            Console.WriteLine($"WebSocketAgent_OnPing:{connId},data:{System.Text.Encoding.UTF8.GetString(data)}");
            CommServices.SendDebugData($"WebSocketAgent_OnPing:{connId},data:{System.Text.Encoding.UTF8.GetString(data)}");
#endif

        }
        private HPSocket.HandleResult _webSocketAgent_OnClose(HPSocket.IWebSocketAgent sender, IntPtr connId, HPSocket.SocketOperation socketOperation, int errorCode)
        {
#if DEBUG
            Log.Error($"OnClose({connId}), socket operation: {socketOperation}, error code: {errorCode}");
            CommServices.SendDebugData($"OnClose({connId}), socket operation: {socketOperation}, error code: {errorCode}");
#endif     
            _isRun = false;
            Reconnect();            
            return HandleResult.Ok;//重连机制。
        }
        public bool SendData(byte[] data)
        {
            bool succcess = _webSocketAgent.Send(_connId, HPSocket.WebSocket.OpCode.Text, data, data.Length);
            return succcess;
        }
        private HPSocket.HandleResult _webSocketAgent_OnOpen(HPSocket.IWebSocketAgent sender, IntPtr connId)
        {
#if DEBUG
            Log.Debug($"_webSocketAgent_OnOpen:{connId}:{sender.Uri}");
            CommServices.SendDebugData($"_webSocketAgent_OnOpen:{connId}");
#endif

            _connId = connId;               
            return HandleResult.Ok;
        }
        private void Reconnect()
        {            
            Task.Run(() =>
            {
               bool success = true;
               if (!_webSocketAgent.HasStarted)
               {
                  success = _webSocketAgent.Start();
               }
               Task.Delay(10000).Wait();
                try
                {
                    _webSocketAgent.Connect();
                }
                catch (Exception ex)
                {
#if DEBUG
                    
                    Log.Error("Reconnect:" + ex.ToString());
#endif
                }
                _isRun = true;
             });
            
        }
        private void StartReconnect()
        {
            Task.Run(() =>
            {
                while(true)
                {                   
                    if (!_webSocketAgent.HasStarted)
                    {
                         _webSocketAgent.Start();
                    }
                    Task.Delay(20000).Wait();
                    try
                    {
                        _webSocketAgent.Connect();
                        _isRun = true;
                        break;
                    }
                    catch (Exception ex)
                    {
#if DEBUG
                        CommServices.SendDebugData("StartReconnect WebSocket Connect:" + ex.ToString());
                        Log.Error("StartReconnect WebSocket Connect:" + ex.ToString());
#endif
                        continue;
                    }
                }
                
            });

        }
    }
}
