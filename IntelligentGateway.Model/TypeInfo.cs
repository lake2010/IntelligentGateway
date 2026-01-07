using Dapper.Contrib.Extensions;
using IntelligentGateway.Model.Attribute;
using IntelligentGateway.Model.Interface;

namespace IntelligentGateway.Model
{
    [Table("TypeInfo")]
    public class TypeInfo :IBase
    {
        [Key]     
        public int ID { get; set; }
        public string TypeName { get; set; }
        public string TableName { get; set; }
        [Ignore]
        [Write(false)]
        public int? TotalRecords { get; set; }
    }
}
