using Microsoft.VisualStudio.TestTools.UnitTesting;
using IntelligentGateway.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Specialized;

namespace IntelligentGateway.Tools.Tests
{
    [TestClass()]
    public class UToolsTests
    {
        [TestMethod()]
        public void MakeFloorDataFromFieldTest()
        {
            StringCollection sc = UTools.MakeFloorDataFromField("0000000000000008");
            Assert.Fail();
        }
    }
}