using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using MQTTnet.Client;
using System.IO.Ports;

namespace IntelligentGateway.Services
{
    public class GlobalVariables
    {
        public static object NextNumberLock = new object();
        public static object SignalPointClearLock = new object();
        public static object EnableControlLock = new object();
        public static List<SignalPoint> SignalPointList = new List<SignalPoint>();
        public static List<SignalPointClear> SignalPointClearList = new List<SignalPointClear>();
        public static List<ControlClear> ControlClears = new List<ControlClear>();
        public static List<SubDeviceInfo> DeviceList = new List<SubDeviceInfo>();
        public static List<CEMSElevatorState> ElevatorState = new List<CEMSElevatorState>();
        public static WebSocketClient IntelligentWebSocketClient { get; set; }//连接智慧平台服务器通讯
        public static TPWebsocketServer IntelligentWebSocketServer { get; set; }//推送梯控状态（任何连接到此服务器都可以接收到）
        public static List<IntPtr> TPWebSocketIntPtrs { get; set; } = new List<IntPtr>();
        public static SerialPortServer SerialPortServer { get; set; } //门口机串口
        public static SerialPortServer DSFSerialPortServer { get; set; } //第三方串口
        public static SerialPortServer SMLSerialPortServer { get; set; } //通力电梯串口

        public static IMqttClient mqttClient;

        //public static IGTCPClient IGTCPClient { get; set; }
        public static IGTCPServer IGTCPServer { get; set; } //CEMS设备
        public static TPWebSocketServerSetting TPWebSocketServerSetting { get; set; } = new TPWebSocketServerSetting();
        public static IGWebSocketServerSetting IGWebSocketServerSetting { get; set; } = new IGWebSocketServerSetting();//人脸平台
        public static DebugWebSocketServer DebugWebSocketServer { get; set; }//调试管理
        public static DebugWebSocketServer DebugSerialWebSocketServer { get; set; }//串口调试
        public static MqttConfigInfo MqttConfigInfoSetting { get; set; } = new MqttConfigInfo();//第三方串口
        public static IGSerialPortSetting IGSerialPortSetting { get; set; } = new IGSerialPortSetting();//门口机串口
        public static IGSerialPortSetting DSFIGSerialPortSetting { get; set; } = new IGSerialPortSetting();//第三方串口
        public static IGSerialPortSetting SMLIGSerialPortSetting { get; set; } = new IGSerialPortSetting();//通力SML串口
        public static IGTCPServerSetting IGTCPServerSetting { get; set; } = new IGTCPServerSetting();//cems服务器
        public static DebugWebSocketServerSetting DebugWebSocketServerSetting { get; set; } = new DebugWebSocketServerSetting();//调试管理配置信息
        public static SerialDebug DebugSerialWebSocketServerSetting { get; set; } = new SerialDebug();//串口调试配置信息
        public static SignalPointSetting SignalPointSetting { get; set; } = new SignalPointSetting();
        public static string Token { get; set; }
        public static string SyncPanelUser { get; set; }
        public static string SyncPanelPassword { get; set; }
        public static System.Collections.Concurrent.ConcurrentDictionary<string, NetDev> PanelDevices = new System.Collections.Concurrent.ConcurrentDictionary<string, NetDev>();
        public static string MasterNO { get; set; }
        public static byte DefineOpenDoorTime { get; set; }
        public static byte DefineCloseDoorTime { get; set; }
        public static int UseMqttCA { get; set; }
        public static string RoomId { get; set; }
        public static int OutWaitTime { get; set; }
        public static string BuildId { get; set; }
        public static string UnitId { get; set; }
        public static int CheckBuild { get; set; }

    }
}
