using Dapper.Contrib.Extensions;
using IntelligentGateway.Model.Attribute;
using System;
using System.Collections.Generic;
using System.Text;

namespace IntelligentGateway.Model.Interface
{
    public interface IBase
    {
        [Key]
        int ID { get; set; }

        [Write(false)]
        [Ignore]
        int? TotalRecords { get; set; }
        //string CustomerWhere { get; set; }
        //string OrderBy { get; set; }
    }
}
