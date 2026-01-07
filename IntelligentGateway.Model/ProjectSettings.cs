using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    public class ProjectSettings
    {
        public TPWebSocketServerSetting TPWebSocketServer { get; set; }
        public IGWebSocketServerSetting IGWebSocketServer { get; set; }
        public IGTCPServerSetting IGTCPServer { get; set; }
        public IGSerialPortSetting IGSerialPort { get; set; }
        public IGSerialPortSetting SMLIGSerialPort { get; set; }
        public SignalPointSetting SignPoint { get; set; }
        public DebugWebSocketServerSetting DebugWebSocketServer { get; set; }

    }
    public class ServerConfig
    {
        public string IPAddress { get; set; }
        public string Port { get; set; }
    }
    public class SignalPointSetting
    {
        public string ClearTime { get; set; }
        public string ControlClearTime { get; set; }
    }
    public class TPWebSocketServerSetting : ServerConfig
    {
    }
    public class IGWebSocketServerSetting : ServerConfig
    {
    }
    public class IGTCPServerSetting : ServerConfig
    {
    }
    public class DebugWebSocketServerSetting : ServerConfig
    {
    }
    public class IGSerialPortSetting
    {
        public string PortName { get; set; }
        public string BaudRate { get; set; }
        public string Parity { get; set; }
        public string DataBits { get; set; }
        public string StopBits { get; set; }
        public string MachineType { get; set; }
        public string DeviceId { get; set; }
    }

    public class MqttConfigInfo
    {
        public string ServerIP { get; set; }
        public string Port { get; set; }
        public string UserName { get; set; }
        public string PassWord { get; set; }
        public string CAPath { get; set; }
    }

    public class ElevatorInfo
    {
        public int OutWaitTime { get; set; }
        public string RoomId { get; set; }
        public string BuildId { get; set; }
        public string UnitId { get; set; }
        public int CheckBuild { get; set; }
    }

    public class SerialDebug
    {
        public string PortName { get; set; }
        public string IPAddress { get; set; }
        public string Port { get; set; }
    }
}
