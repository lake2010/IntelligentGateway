using System.Threading;
using System.Threading.Tasks;

namespace HDSmartCommunity.BUS.MqttBUS
{
    public class TaskDevice
    {
        public int Count { get; set; }
        public Task t { get; set; }
        public string DeviceID { get; set; }
        public CancellationTokenSource TokenSource { get; set; }
    }
}