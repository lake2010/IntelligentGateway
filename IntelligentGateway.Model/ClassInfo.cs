using Dapper.Contrib.Extensions;
using IntelligentGateway.Model.Attribute;
using IntelligentGateway.Model.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model
{
    [Serializable]
    [Table("ClassInfo")]
    public class ClassInfo : IBase
    {
        [Key]
        public int ID { get; set; }
        public string ClassName { get; set; }

        [Write(false)]
        [Ignore]
        public int? TotalRecords { get; set; }
    }
}
