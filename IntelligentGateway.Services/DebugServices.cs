using IntelligentGateway.Model;
using IntelligentGateway.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class DebugServices
    {
        public ResponseMessage StartDebug()
        {
            string IPAddress = GlobalVariables.DebugWebSocketServerSetting.IPAddress;
            ushort Port = ushort.Parse(GlobalVariables.DebugWebSocketServerSetting.Port);
            ResponseMessage responseMessage = new ResponseMessage();
            DebugWebSocketServer server = new DebugWebSocketServer(IPAddress, Port);
            if (server.Start())
            {
                GlobalVariables.DebugWebSocketServer = server;
                responseMessage.errmsg = "启动成功!";
                responseMessage.data = IPAddress + ":" + Port;
            }
            else
            {
                responseMessage.errcode = 1;
                responseMessage.errmsg = "启动失败!";
            }
            return responseMessage;
        }

        public ResponseMessage StartSerialDebug()
        {
            string IPAddress = GlobalVariables.DebugSerialWebSocketServerSetting.IPAddress;
            ushort Port = ushort.Parse(GlobalVariables.DebugSerialWebSocketServerSetting.Port);
            ResponseMessage responseMessage = new ResponseMessage();
            DebugWebSocketServer server = new DebugWebSocketServer(IPAddress, Port);
            if (server.Start())
            {
                GlobalVariables.DebugSerialWebSocketServer = server;
                responseMessage.errmsg = "启动成功!";
                responseMessage.data = IPAddress + ":" + Port;
            }
            else
            {
                responseMessage.errcode = 1;
                responseMessage.errmsg = "启动失败!";
            }
            return responseMessage;
        }
        public ResponseMessage StoptDebug()
        {
            ResponseMessage responseMessage = new ResponseMessage();
            if (GlobalVariables.DebugWebSocketServer != null)
            {
                if (GlobalVariables.DebugWebSocketServer.Stop())
                {
                    GlobalVariables.DebugWebSocketServer = null;
                    responseMessage.errmsg = "关闭成功!";
                }
                else
                {
                    responseMessage.errcode = 1;
                    responseMessage.errmsg = "关闭失败!";
                }
            }
            return responseMessage;
        }

        public ResponseMessage StoptSerialDebug()
        {
            ResponseMessage responseMessage = new ResponseMessage();
            if (GlobalVariables.DebugSerialWebSocketServer != null)
            {
                if (GlobalVariables.DebugSerialWebSocketServer.Stop())
                {
                    GlobalVariables.DebugSerialWebSocketServer = null;
                    responseMessage.errmsg = "关闭成功!";
                }
                else
                {
                    responseMessage.errcode = 1;
                    responseMessage.errmsg = "关闭失败!";
                }
            }
            return responseMessage;
        }
    }
}
