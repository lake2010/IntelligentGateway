using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Platform
{
    [Serializable]
    [Table("PersonInfo")]
    public class PersonInfo
    {
        public string personID { get; set; }
        public int personType { get; set; }
        public string personName { get; set; }  
        public int sex { get; set; }
        public string cardNO { get; set; }
        public string personPhoto { get; set; }
        public string frontFloor { get; set; }
        public string backFloor { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }

    }
}
