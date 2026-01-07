using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Panel
{
    public class SavePerson
    {
        public PersonInfo @params { get; set; }
        public string Token { get;set; }
    }
    public class PersonInfo
    {
        public string PersonID { get; set; }
        public string PersonName { get; set; }
        public int Gender { get; set; }
        public int DepartID { get;set; }
        public int Authority { get; set; }
        public string ICCardID { get; set; }
        public long EffectiveTime { get; set; }
        public long ExpireTime { get; set; }

    }
}
