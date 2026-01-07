using Microsoft.VisualStudio.TestTools.UnitTesting;
using IntelligentGateway.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services.Tests
{
    [TestClass()]
    public class SerialMCMessageProcessTests
    {
        [TestMethod()]
        public void ProcessSerialDataTest()
        {
            byte[] bytes = new byte[]
            {
                02, 61,64, 30,36, 30,35, 34,61, 35,31, 30,30, 30,66, 36,61, 37,64, 62,37, 03
            };
            byte temp1 = IGTCPServerMessageProcess.ConvertValue("40,2");
            string temp = Tools.UTools.ToHexs(bytes);
            int a = 101010003;
            string v = a.ToString();
            int buidingID = int.Parse(v.Substring(1, 2));
            int unitID = int.Parse(v.Substring(3,2));
            int NO = int.Parse(v.Substring(5,4));
            int b = 1040302;
            string v1 = b.ToString();
            int FloorID = 0;
            int InNO = 0;
            if (v1.Length == 7)
            {
                buidingID = int.Parse(v1.Substring(0, 1));
                unitID = int.Parse(v1.Substring(1, 2));
                FloorID = int.Parse(v1.Substring(3, 2));
                InNO = int.Parse(v1.Substring(5, 2));
            }
            else
            {
                buidingID = int.Parse(v1.Substring(0, 2));
                unitID = int.Parse(v1.Substring(2, 2));
                FloorID = int.Parse(v1.Substring(4, 2));
                InNO = int.Parse(v1.Substring(6, 2));
            }           

            SerialMCMessageProcess.ProcessSerialData(bytes);
            Assert.Fail();
        }
        [TestMethod()]
        public void QRCodeProcess()
        {
            byte[] bytes = new byte[] { 0x00, 0x8B, 0x00, 0x00, 0x00, 0x09, 0x00, 0x10, 0x00, 0x37, 0x00, 0x01, 0x02, 0x00, 0x01 };

            //byte[] bytes = new byte[] { 0x00, 0x8B, 0x00, 0x00, 0x00, 0x09, 0x00, 0x10, 0x00, 0x37, 0x00, 0x01, 0x02, 0x00, 0x02 };
            IGTCPServerMessageProcess.QRCodeProcess(bytes);
        }
    }
}