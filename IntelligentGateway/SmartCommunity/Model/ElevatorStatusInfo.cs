using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class ElevatorStatusInfo
    {
        public int PowerStatus { get; set; }
        public int HDConnect { get; set; }
        public int TKStatus { get; set; }
        public int HDTKStatus { get; set; }
    }
    public class ElevatorPoint
    {
        public int physicalfloor { get; set; } //电梯物理楼层
        public string Showfloor { get; set; }//电梯显示楼层
        public int up { get; set; }//电梯上行
        public int down { get; set; }//电梯下行
        public int frontdooropening { get; set; }//前门开门中
        public int frontdooropened { get; set; }//前门已打开
        public int frontdoorcloseing { get; set; }//前门关门中
        public int frontdoorclosed { get; set; }//前门已关闭
        public int behinddooropening { get; set; }//后门开门中
        public int behinddooropened { get; set; }//后门已打开
        public int behinddoorcloseing { get; set; }//后门关门中
        public int behinddoorclosed { get; set; }//后门已关闭
        public int falut { get; set; }//电梯故障
        public int overhaul { get; set; }//检修
        public int fire { get; set; }//消防
        public int glink { get; set; }//glink状态
        public int clink { get; set; }//clink状态
        public int can { get; set; }//can状态
        public int control { get; set; }//梯控状态
        public string version { get; set; }//版本
        public int packet { get; set; }//丢包数
    }
}
