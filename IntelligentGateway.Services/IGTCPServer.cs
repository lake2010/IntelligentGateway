using HPSocket;
using HPSocket.Tcp;
using IntelligentGateway.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace IntelligentGateway.Services
{
    public class IGTCPServer
    {
        TcpServer _tcpServer;
        public IGTCPServer(string IPAddress, ushort Port)
        {
            _tcpServer = new TcpServer();
            _tcpServer.Port = Port;
            _tcpServer.Address = IPAddress;
            _tcpServer.OnReceive += _tcpServer_OnReceive;
            _tcpServer.OnAccept += _tcpServer_OnAccept;
            _tcpServer.OnClose += _tcpServer_OnClose;
            _tcpServer.OnSend += _tcpServer_OnSend; 
        }
        public List<IntPtr> GetAllIntPtrs()
        {
            return _tcpServer.GetAllConnectionIds();
        }
        public string GetIpAddress(IntPtr intPtr)
        {
            ushort port = 0;
            string ipAddress = string.Empty;
            _tcpServer.GetRemoteAddress(intPtr,out ipAddress,out port);
            return ipAddress;
        }
        public bool IsRun
        {
            get { return _tcpServer.HasStarted; }
        }
        private HPSocket.HandleResult _tcpServer_OnAccept(HPSocket.IServer sender, IntPtr connId, IntPtr client)
        {
            string ipAddress = string.Empty;
            ushort port = 0;
            _tcpServer.GetRemoteAddress(connId, out ipAddress, out port);
            IntelligentGatewayServices.sendDevStateUpdate(ipAddress, 1);
#if DEBUG           
            Log.Debug($"{ipAddress}:{port}connected!");
#endif
            return HPSocket.HandleResult.Ok;
        }

        private HPSocket.HandleResult _tcpServer_OnSend(HPSocket.IServer sender, IntPtr connId, byte[] data)
        {
#if DEBUG
            string address = string.Empty;
            ushort port = 0;
            _tcpServer.GetRemoteAddress(connId, out address, out port);     
            CommServices.SendDebugData($"senddatato:{address}:{port}:{UTools.ToHexs(data)}");
            //Log.Debug($"senddatato:{address}:{port}:{UTools.ToHexs(data)}");
#endif
            return HPSocket.HandleResult.Ok;
        }

        private HPSocket.HandleResult _tcpServer_OnClose(HPSocket.IServer sender, IntPtr connId, HPSocket.SocketOperation socketOperation, int errorCode)
        {
            string ipAddress = string.Empty;
            ushort port = 0;
            _tcpServer.GetRemoteAddress(connId, out ipAddress, out port);
            IntelligentGatewayServices.sendDevStateUpdate(ipAddress, 2);
#if DEBUG           
            Log.Debug($"{ipAddress}:{port} close:{socketOperation}:errcode:{errorCode}");
#endif
            return HPSocket.HandleResult.Ok;
        }

        private HPSocket.HandleResult _tcpServer_OnReceive(HPSocket.IServer sender, IntPtr connId, byte[] data)
        {
#if DEBUG
            string ipAddress = string.Empty;
            ushort port = 0;
            _tcpServer.GetRemoteAddress(connId, out ipAddress, out port);
            CommServices.SendDebugData($"{ipAddress}:{port} ReceviceData:{UTools.ToHexs(data)}");           
#endif
            if (data.Length <= 3) return HPSocket.HandleResult.Ok;
            if (data[0] != 0xA7) return HPSocket.HandleResult.Ok;
            if (data[3] == 0x03)
            {
                if (data[4] == 0x01)
                {
                    ushort SNO = BitConverter.ToUInt16(new byte[] { data[2], data[1] }, 0);
                    IGTCPServerMessageProcess.MessageUnPacket(data, SNO);
                }
                //else if(data[4] ==0x03)
                //{
                //    ushort SNO = BitConverter.ToUInt16(new byte[] { data[2], data[1] }, 0);
                //    IGTCPServerMessageProcess.MessageUnPacket03(data, SNO);
                //}
            }

            return HPSocket.HandleResult.Ok;
        }
        public bool SendData(string Address,byte[] data)
        {
            IntPtr intPtr = IntPtr.Zero;
            List<IntPtr> lst = _tcpServer.GetAllConnectionIds();
            foreach (var item in lst)            
            {
                string address = string.Empty;
                ushort port = 0;
                this._tcpServer.GetRemoteAddress(item, out address, out port);
                if(address.Equals(Address))
                {
                    intPtr = item;
                    break;
                }
            };
            if (intPtr != IntPtr.Zero)
            {
                return _tcpServer.Send(intPtr, data, data.Length);
            }
            else return false;
        }
        public bool SendData(IntPtr intPtr, byte[] data)
        {
            return _tcpServer.Send(intPtr, data, data.Length);
        }
        public bool Start()
        {
            if (!_tcpServer.Start())
            {
                return false;
            }
            else return true;
        }
    }
}
