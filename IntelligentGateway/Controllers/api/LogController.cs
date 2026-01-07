using IntelligentGateway.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
       
        [HttpPost]
        [Route("GetData")]
        public ResponseMessage GetData()
        {
            ResponseMessage message = new ResponseMessage();            
            string webRootPath = AppDomain.CurrentDomain.BaseDirectory+ Path.DirectorySeparatorChar+ "logs";
            string[] Files = Directory.GetFiles(webRootPath,"*.log").OrderBy(t => { return t; }).ToArray();
            if (Files.Length > 0)
            {
                List<DownLog> list = new List<DownLog>();
                foreach (string file in Files)
                {                    
                    string FileName = Path.GetFileName(file);
                    string url = HttpContext.Request.Scheme+@"://" +HttpContext.Request.Host + @"/logs/" + FileName;
                    DownLog downLog = new DownLog();
                    downLog.FileName = FileName;
                    downLog.Url = url;
                    list.Add(downLog);
                }
                message.data = list;
            }
            return message;
        }
    }
}
