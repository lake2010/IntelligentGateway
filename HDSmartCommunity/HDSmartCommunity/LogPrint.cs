using HDSmartCommunity.BUS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity
{
    public class LogPrint
    {
        public int isPrint;
        public void Log(string cmd)
        {
            if (isPrint == 1)
            {
                LogHelper.Log(cmd);
            }
        }

        public int GetPrint()
        {
            return isPrint;
        }
    }
}
