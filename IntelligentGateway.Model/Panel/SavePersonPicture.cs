using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Model.Panel
{
    public class SavePersonPicture
    {
        public PictureInfo @params {  get; set; }
        public string Token { get; set; }
    }
    public class PictureInfo
    {
        public string PersonID { get; set; }
        public string Picture { get; set; }
    }
}
