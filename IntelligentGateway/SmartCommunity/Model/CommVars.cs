using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.Model
{
    public class CommVars
    {
        public static string AreaId
        {
            get
            {
                return Configuration.GetSection("AreaId").Value;
            }
        }

        private static IConfiguration _configuration;
        public static IConfiguration Configuration
        {

            set
            {
                _configuration = value;
            }
            get
            {
                return _configuration;
            }
        }
    }
}
