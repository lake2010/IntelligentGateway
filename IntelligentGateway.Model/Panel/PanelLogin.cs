using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Panel
{
    public class PanelLoginRequest
    {
        public LoginInfo @params { get; set; }
    }
    public class LoginInfo
    {
        public string UserName { get;set; }
        public string Password { get;set; }
        public int ForceLogin { get; set; } 

    }
    public class PanelResponseMessage
    {
        public string method { get; set; }
        public ResponseParams @params{get;set;}
        public int result { get; set; }

    }
    public class ResponseParams
    {
        public string Token { get; set; }
        public string UserGroup { get; set; }
    }

}
