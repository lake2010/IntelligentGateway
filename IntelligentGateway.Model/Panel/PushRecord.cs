using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Panel
{
    public class PushRecord
    {
        public string Cmd { get; set; }
        public string DeviceID { get; set; }
        public int GauzeResult { get; set; }
        public long ICCardCount { get; set; }
        public string ICCardNO { get; set; }
        public string IDCardNO { get; set; }
        public int Latitude { get; set; }
        public int Longitude { get; set; }
        public string PassInOut { get; set; }
        public string PersonID { get; set; }
        public int PersonIndex { get; set; }
        public string PersonName { get; set; }
        public string QRCode { get; set; }
        public int RecordID { get; set; }
        public int RecordPass { get; set; }
        public string RecordPicture { get; set; }
        public long RecordTime { get; set; }
        public int RecordType { get; set; }
        public int SatetyHatResult { get; set; }
        public double Similarity { get; set; }
        public int Temperature { get; set; }
        public object VendorInfo { get; set; }

    }

    public class ReturnRecord
    {
        public string Cmd { get; set; }
        public int RecordID { get; set; }
    }
}
