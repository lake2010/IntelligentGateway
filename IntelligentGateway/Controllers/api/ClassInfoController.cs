using IntelligentGateway.Model;
using IntelligentGateway.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassInfoController : ControllerBase
    {
        [HttpPost]
        [Route("Delete")]
        public ResponseMessage Delete(ClassInfo t)
        {
            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.Delete(t);
        }
        [HttpPost]
        [Route("Insert")]
        public ResponseMessage Insert(ClassInfo t)
        {

            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.Insert(t);
        }
        [HttpPost]
        [Route("SelectAllByFilter")]
        public ResponseMessage SelectAllByFilter(ClassInfo t, int startindex, int endindex)
        {
            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.SelectAllByFilter(t, startindex, endindex);
        }
        [HttpPost]
        [Route("SelectAllData")]
        public ResponseMessage SelectAllData()
        {
            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.SelectAllData();
        }
        [HttpPost]
        [Route("SelectByFilter")]
        public ResponseMessage SelectByFilter(ClassInfo t)
        {
            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.SelectByFilter(t);
        }
        [HttpPost]
        [Route("SelectByKey")]
        public ResponseMessage SelectByKey(int Key)
        {
            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.SelectByKey(Key);
        }
        [HttpPost]
        [Route("Update")]
        public ResponseMessage Update(ClassInfo t)
        {
            DaServices<ClassInfo> services = new DaServices<ClassInfo>();
            return services.Update(t);
        }
    }
}
